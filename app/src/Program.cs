using System;
using System.Reflection;
using System.Threading;
using System.Windows;

[assembly: AssemblyTitle("小冰桌宠")]
[assembly: AssemblyDescription("小冰 10.6.2 · GitHub 更新版")]
[assembly: AssemblyProduct("小冰桌宠")]
[assembly: AssemblyMetadata("XiaobingChannel", Xiaobing.UpdateKey.Pin)]
[assembly: AssemblyVersion("10.6.2.0")]
[assembly: AssemblyFileVersion("10.6.2.0")]

namespace Xiaobing
{
#if !VERIFY
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            bool first;
            using (var single = new Mutex(false, @"Local\Xiaobing.Fox.352A5E51.1", out first))
            {
                if (!first)
                {
                    MessageBox.Show("小冰已经在运行啦。它躲起来或开启了鼠标穿透时，单击任务栏托盘里的小冰即可恢复。也可右键托盘图标选「回到主屏右下角」。","小冰桌宠");
                    return;
                }
                try
                {
                    OnlineUpdate.Finish();
                    var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
                    app.Run(new Desktop());
                }
                catch (Exception e)
                {
                    MessageBox.Show("小冰暂时遇到了问题，请关闭后重试。\n" + e.GetBaseException().Message, "小冰桌宠");
                }
            }
        }
    }
#endif
}
