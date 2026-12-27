using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Xiaobing
{
    // Generated files follow the executable, never the shell's working directory.
    internal static class LocalExports
    {
        internal const string Relative = @"小冰的记忆\导出";
        internal const string Failure = "未能保存。请检查安装目录下的「小冰的记忆 → 导出」是否可写，以及磁盘空间是否充足。";
#if VERIFY
        internal static string TestRoot;
#endif
        static string Root
        {
            get
            {
#if VERIFY
                if (TestRoot != null) return TestRoot;
#endif
                return InstallLocation.Root;
            }
        }

        static void RequireDirectory(string path)
        {
            FileAttributes attrs = File.GetAttributes(path);
            if ((attrs & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != FileAttributes.Directory)
                throw new IOException("请选择普通文件夹。");
        }

        static void CheckParents(DirectoryInfo directory)
        {
            if (directory.Parent != null) CheckParents(directory.Parent);
            RequireDirectory(directory.FullName);
        }

        internal static void CheckFolder(string folder)
        {
            CheckParents(new DirectoryInfo(folder));
        }

        internal static string Folder()
        {
            var root = new DirectoryInfo(Root);
            CheckParents(root);
            string folder = root.FullName;
            // Check the memory directory before creating anything beneath it.
            foreach (string segment in Relative.Split('\\'))
            {
                folder = Path.Combine(folder, segment);
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                RequireDirectory(folder);
            }
            return folder;
        }

        static string NewPath(string label, string extension)
        {
            // Some labels include dates originating in imported diaries.
            var safe = new StringBuilder();
            foreach (char c in label ?? "")
            {
                if (char.IsLetterOrDigit(c) || c == '-' || c == '_') safe.Append(c);
                if (safe.Length == 24) break;
            }
            if (safe.Length == 0) safe.Append("纪念");
            string now = DateTime.Now.ToString("yyyyMMdd-HHmmssfff", CultureInfo.InvariantCulture);
            return Path.Combine(Folder(), "小冰-" + safe + "-" + now + "-" +
                Guid.NewGuid().ToString("N").Substring(0, 8) + extension);
        }

        internal static string Progress(Func<string, bool> write)
        {
            string target = NewPath("进度", ".json");
            // Storage.ExportDiary verifies and atomically publishes the JSON itself.
            if (!write(target)) throw new IOException("导出进度失败。");
            return target;
        }

        internal static string Picture(string label, Action<Stream> write)
        {
            string target = NewPath(label, ".png");
            string folder = Path.GetDirectoryName(target);
            string temporary = Path.Combine(folder, ".photo-" + Guid.NewGuid().ToString("N") + ".tmp");
            bool created = false;
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    created = true;
                    write(stream);
                    if (stream.Length == 0) throw new InvalidDataException();
                    stream.Flush(true);
                }
                CheckParents(new DirectoryInfo(folder));
                File.Move(temporary, target); // Never replace an existing export.
                created = false;
                return target;
            }
            finally
            {
                if (created)
                {
                    try
                    {
                        CheckParents(new DirectoryInfo(folder));
                        File.Delete(temporary);
                    }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }

        internal static string Saved(string path)
        {
            return "已保存到安装目录下的 " + Path.Combine(Relative, Path.GetFileName(path));
        }
    }
}
