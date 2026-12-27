using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace Xiaobing
{
    // This file is deliberately separate from transferable diaries and snapshots.
    internal sealed class LlmSettings
    {
        internal string Endpoint = "", Model = "", Key = "";
        internal bool Stream = true;

        const string DirectoryName = "本机设置", FileName = "AI连接.dat";
        const string CannotDecode = "本机无法解密 AI 设置，请重新填写并保存。";
        const string PathError = "请使用普通文件和本地文件夹保存 AI 设置，不能使用链接。";
        const int Limit = 65536;
        static readonly object Gate = new object();
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);

        static void Check(string endpoint, string model, string key)
        {
            if (endpoint.Length > 4096 || model.Length > 1024 || key.Length > 8192 ||
                endpoint.IndexOfAny(new[]{'\r','\n','\0'}) >= 0 ||
                model.IndexOfAny(new[]{'\r','\n','\0'}) >= 0 ||
                key.IndexOfAny(new[]{'\r','\n','\0'}) >= 0)
                throw new InvalidOperationException("请检查 AI 设置的长度和换行符。");
        }

        byte[] Encrypted(bool includeKey)
        {
            string endpoint = Endpoint ?? "", model = Model ?? "", key = includeKey ? Key ?? "" : "";
            Check(endpoint, model, key);
            // Encrypt the whole record before opening a temporary file.
            using (var buffer = new MemoryStream(Limit))
            {
                byte[] plain = null;
                try
                {
                    using (var writer = new BinaryWriter(buffer, Utf8, true))
                    {
                        writer.Write((byte)1);
                        writer.Write(endpoint);
                        writer.Write(model);
                        writer.Write(key);
                        writer.Write(Stream);
                    }
                    plain = buffer.ToArray();
                    return ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser);
                }
                finally
                {
                    if (plain != null) Array.Clear(plain, 0, plain.Length);
                    Array.Clear(buffer.GetBuffer(), 0, (int)buffer.Length);
                }
            }
        }

        static LlmSettings Decode(byte[] encrypted)
        {
            byte[] plain = null;
            try
            {
                plain = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
                using (var reader = new BinaryReader(new MemoryStream(plain, false), Utf8))
                {
                    if (reader.ReadByte() != 1) throw new InvalidDataException();
                    var settings = new LlmSettings {
                        Endpoint = reader.ReadString(), Model = reader.ReadString(), Key = reader.ReadString()
                    };
                    int flag = reader.ReadByte();
                    if (flag > 1 || reader.BaseStream.Position != plain.Length) throw new InvalidDataException();
                    settings.Stream = flag == 1;
                    Check(settings.Endpoint, settings.Model, settings.Key);
                    return settings;
                }
            }
            catch (Exception) { throw new InvalidOperationException(CannotDecode); }
            finally { if (plain != null) Array.Clear(plain, 0, plain.Length); }
        }

        // Check all components from the volume down, opening each link itself.
        // Keep directory handles open without delete sharing during the operation.
        internal sealed class LocalPath : IDisposable
        {
            const uint ReadAttributes = 0x80, ReadAccess = 0x80000000;
            const uint OpenExisting = 3, OpenReparsePoint = 0x00200000, BackupSemantics = 0x02000000;
            const uint ReplaceExisting = 1, WriteThrough = 8;
            [StructLayout(LayoutKind.Sequential)]
            struct Information
            {
                public FileAttributes Attributes;
                public System.Runtime.InteropServices.ComTypes.FILETIME Created, Accessed, Written;
                public uint Volume, SizeHigh, SizeLow, Links, IndexHigh, IndexLow;
            }
            [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
            static extern SafeFileHandle CreateFile(string path, uint access, FileShare share, IntPtr security,
                uint disposition, uint flags, IntPtr template);
            [DllImport("kernel32.dll", SetLastError=true)]
            static extern bool GetFileInformationByHandle(SafeFileHandle handle, out Information info);
            [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
            static extern bool MoveFileEx(string from, string to, uint flags);

            readonly List<SafeFileHandle> parents = new List<SafeFileHandle>();
            internal string FilePath;
            internal static SafeFileHandle Open(string path, bool directory, bool read)
            {
                SafeFileHandle handle = CreateFile(path, read ? ReadAccess : ReadAttributes,
                    directory ? FileShare.ReadWrite : FileShare.Read, IntPtr.Zero, OpenExisting,
                    OpenReparsePoint | BackupSemantics, IntPtr.Zero);
                if (handle.IsInvalid)
                {
                    int error = Marshal.GetLastWin32Error();
                    handle.Dispose();
                    if (error == 2 || error == 3) return null;
                    throw new IOException();
                }
                Information info;
                if (!GetFileInformationByHandle(handle, out info) ||
                    (info.Attributes & (FileAttributes.ReparsePoint | FileAttributes.Device)) != 0 ||
                    ((info.Attributes & FileAttributes.Directory) != 0) != directory ||
                    (!directory && info.Links != 1))
                {
                    handle.Dispose();
                    throw new InvalidOperationException(PathError);
                }
                return handle;
            }
            void Pin(DirectoryInfo directory)
            {
                if (directory.Parent != null) Pin(directory.Parent);
                var handle = Open(directory.Parent == null ? directory.FullName :
                    directory.FullName.TrimEnd(Path.DirectorySeparatorChar), true, false);
                if (handle == null) throw new IOException();
                parents.Add(handle);
            }
            internal bool Prepare(bool create, bool memory = false, bool profiles = false)
            {
                if (memory && profiles) throw new InvalidOperationException("请指定一类本机设置。");
                var root = new DirectoryInfo(InstallLocation.Root);
                if (root.FullName.StartsWith(@"\\",StringComparison.Ordinal)) throw new InvalidOperationException(PathError);
                Pin(root);
                string folder = Path.Combine(root.FullName, DirectoryName);
                var handle = Open(folder, true, false);
                if (handle == null)
                {
                    if (!create) return false;
                    Directory.CreateDirectory(folder);
                    handle = Open(folder, true, false);
                    if (handle == null) throw new IOException();
                }
                parents.Add(handle);
                FilePath = Path.Combine(folder, profiles ? "AI模型.dat" : memory ? "AI记忆.dat" : FileName);
                return true;
            }
            internal bool Exists()
            {
                using (var handle = Open(FilePath, false, false)) return handle != null;
            }
            internal void Commit(byte[] encrypted)
            {
                bool replace = Exists();
                string temp = Path.Combine(Path.GetDirectoryName(FilePath), Guid.NewGuid().ToString("N") + ".tmp");
                bool owned = false;
                try
                {
                    using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        owned = true;
                        stream.Write(encrypted, 0, encrypted.Length);
                        stream.Flush(true);
                    }
                    if (Exists() != replace || !MoveFileEx(temp, FilePath, WriteThrough | (replace ? ReplaceExisting : 0u)))
                        throw new IOException();
                    owned = false;
                }
                finally
                {
                    if (owned) { try { File.Delete(temp); } catch (Exception) { } }
                }
            }
            public void Dispose()
            {
                for (int i = parents.Count-1; i >= 0; --i) parents[i].Dispose();
            }
        }

        internal static LlmSettings Load()
        {
            lock (Gate)
            try
            {
                using (var path = new LocalPath())
                {
                    if (!path.Prepare(false)) return null;
                    using (var handle = LocalPath.Open(path.FilePath, false, true))
                    {
                        if (handle == null) return null;
                        using (var stream = new FileStream(handle, FileAccess.Read))
                        using (var reader = new BinaryReader(stream))
                        {
                            if (stream.Length == 0 || stream.Length > Limit) throw new InvalidOperationException(CannotDecode);
                            byte[] bytes = reader.ReadBytes((int)stream.Length);
                            if (bytes.Length != stream.Length) throw new IOException();
                            return Decode(bytes);
                        }
                    }
                }
            }
            catch (InvalidOperationException) { throw; }
            catch (Exception) { throw new InvalidOperationException("无法读取 AI 设置，请检查本机设置目录的权限。"); }
        }

        internal void Save(bool includeKey = false)
        {
            lock (Gate)
            try
            {
                byte[] encrypted = Encrypted(includeKey);
                using (var path = new LocalPath())
                {
                    path.Prepare(true);
                    path.Commit(encrypted);
                }
            }
            catch (InvalidOperationException) { throw; }
            catch (CryptographicException) { throw new InvalidOperationException("Windows 无法加密 AI 设置，本次未保存。"); }
            catch (Exception) { throw new InvalidOperationException("未能保存 AI 设置，请检查目录权限和磁盘空间。"); }
        }

        internal static void Clear()
        {
            lock (Gate)
            try
            {
                using (var path = new LocalPath())
                {
                    if (path.Prepare(false) && path.Exists()) File.Delete(path.FilePath);
                }
            }
            catch (InvalidOperationException) { throw; }
            catch (Exception) { throw new InvalidOperationException("未能清除 AI 设置，请检查文件权限。"); }
        }
    }
}
