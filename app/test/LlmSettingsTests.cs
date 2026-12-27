using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Xiaobing
{
    internal static class LlmSettingsTests
    {
        static void Expect(bool condition, string detail)
        {
            if (!condition) throw new Exception("Settings test failed: " + detail);
        }
        static void Rejected(Action action, string message)
        {
            try { action(); }
            catch (InvalidOperationException e)
            {
                Expect(e.Message.Contains(message) && !e.Message.Contains("synthetic") &&
                    !e.Message.Contains(AppDomain.CurrentDomain.BaseDirectory) && e.InnerException == null,
                    "sanitized error");
                return;
            }
            throw new Exception("Settings test failed: operation should have been rejected.");
        }
        internal static void Run()
        {
            string root = AppDomain.CurrentDomain.BaseDirectory;
            string folder = Path.Combine(root,"本机设置"), file = Path.Combine(folder,"AI连接.dat");
            // Do not open or change an existing settings folder, even in a test build.
            if (Directory.GetFileSystemEntries(root, "本机设置").Length != 0)
                throw new InvalidOperationException("请在不含本机设置的独立测试目录中运行。");
            const string host = "https://synthetic.invalid/v1/chat/completions";
            const string model = "synthetic-测试模型";
            string fake = "synthetic-" + Guid.NewGuid().ToString("N");
            var settings = new LlmSettings { Endpoint=host, Model=model, Key=fake };
            Expect(settings.Stream && LlmSettings.Load()==null, "default stream, absent load");
            LlmSettings.Clear();
            Expect(!Directory.Exists(folder), "no implicit folder");
            settings.Save();
            var saved = LlmSettings.Load();
            Expect(saved.Stream && saved.Endpoint==host && saved.Model==model && saved.Key=="", "no key by default");
            Expect(settings.Key==fake, "session key untouched");
            settings.Stream=false;
            settings.Save(true);
            saved=LlmSettings.Load();
            Expect(!saved.Stream && saved.Key==fake && saved.Model==model && saved.Endpoint==host, "explicit key round trip");
            byte[] cipher = File.ReadAllBytes(file);
            string encrypted = Encoding.UTF8.GetString(cipher);
            Expect(!encrypted.Contains(host) && !encrypted.Contains(model) && !encrypted.Contains(fake), "no plaintext");
            byte[] decoded = ProtectedData.Unprotect(cipher, null, DataProtectionScope.CurrentUser);
            try { Expect(Encoding.UTF8.GetString(decoded).Contains(fake),"DPAPI current user"); }
            finally { Array.Clear(decoded, 0, decoded.Length); }
            using(var hold = new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read))
                Rejected(()=>settings.Save(false), "保存");
            Expect(LlmSettings.Load().Key==fake && Directory.GetFiles(folder).Length==1, "atomic replacement failure");
            settings.Save(false);
            Expect(LlmSettings.Load().Key=="", "explicit key removal");
            settings.Key = "synthetic-invalid\r\nkey";
            Rejected(()=>settings.Save(true),"换行");
            Expect(LlmSettings.Load().Key=="", "validation preserves previous record");
            File.WriteAllBytes(file,new byte[] {1,2,3,4});
            Rejected(()=>LlmSettings.Load(),"重新填写");
            Expect(new FileInfo(file).Length==4, "never rewrite corrupt file on load");
            File.WriteAllBytes(file,new byte[65537]);
            Rejected(()=>LlmSettings.Load(),"重新填写");
            settings.Key=fake;
            settings.Save(true);
            Expect(LlmSettings.Load().Key==fake, "replacement after explicit recovery");
            LlmSettings.Clear();
            LlmSettings.Clear();
            Expect(LlmSettings.Load()==null && Directory.GetFileSystemEntries(folder).Length==0, "idempotent clear");
            Console.WriteLine("PASS: local settings, user-bound DPAPI, explicit opt-in, atomic failures, recovery and clear.");
        }
    }
}
