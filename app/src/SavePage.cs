using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using FilePath = System.IO.Path;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        internal Storage ProgressStore { get { return storage; } }
    }

    internal sealed partial class Storage
    {
        internal string SaveDirectory { get { return FilePath.GetDirectoryName(path); } }
        internal DateTime? LastWrite()
        {
            try {
                var item=new FileInfo(path);
                if(item.Exists && (item.Attributes & FileAttributes.ReparsePoint)==0)return item.LastWriteTime;
            } catch(IOException) { }
              catch(UnauthorizedAccessException) { }
              catch(System.Security.SecurityException) { }
            return null;
        }
    }

    internal sealed partial class LinkWindow
    {
        TextBlock saveHeading, saveDetail, saveCopy;
        Button saveNow, exportProgress;
        string latestBackup;
        int backupCount;

        static string DateLabel(DateTime when)
        {
            return when.ToString(when.Date==DateTime.Today?"今天 HH:mm:ss":
                when.Year==DateTime.Today.Year?"M 月 d 日 HH:mm":"yyyy-MM-dd HH:mm",CultureInfo.InvariantCulture);
        }

        void RefreshSavePage(bool refreshList)
        {
            var store=host.ProgressStore;
            if(refreshList){
                string[] names=store.Backups();
                backupCount=names.Length;
                latestBackup="";
                DateTime when;
                if(names.Length>0 && DateTime.TryParseExact(names[0].Substring(0,23),"yyyy-MM-dd_HH-mm-ss-fff",
                    CultureInfo.InvariantCulture,DateTimeStyles.None,out when)){
                    string kind=FilePath.GetFileNameWithoutExtension(names[0]).Substring(24);
                    latestBackup=DateLabel(when)+"  ·  "+kind;
                }
            }
            DateTime? write=store.LastWrite();
            bool unavailable=store.ReadOnly||store.Error;
            bool warning=unavailable || store.BackupFailed || !write.HasValue;
            string heading=store.ReadOnly?"进度保护中":store.Error?"上次保存失败":
                store.BackupFailed?"备份需要检查":write.HasValue?"陪伴记录":"等待首次保存";
            if(saveHeading.Text!=heading){
                saveHeading.Text=heading;
                saveHeading.Foreground=Ink(warning?"#993D22":"#124F56");
            }
            saveDetail.Text=store.ReadOnly?"当前为只读，请检查文件占用或查看备份。":
                store.Error?"请检查磁盘空间和存档目录的写入权限。":
                write.HasValue?"上次保存    "+DateLabel(write.Value):"首次保存后，这里会显示写入时间。";
            saveCopy.Text=store.BackupFailed?store.BackupMessage:
                backupCount!=0?"最近备份    "+latestBackup+"  ·  共 "+backupCount+" 份":
                store.ReadOnly?"未找到备份。请先保留原文件，检查后重启。":"还没有备份，可以先保存一份。";
            saveCopy.ToolTip=saveCopy.Text;
            saveNow.IsEnabled=!store.ReadOnly;
            exportProgress.IsEnabled=!unavailable;
        }

        void OpenSaveFolder(bool exports)
        {
            hint.ToolTip=null;
            try {
                string folder=exports?LocalExports.Folder():host.ProgressStore.SaveDirectory;
                if(!Directory.Exists(folder))throw new DirectoryNotFoundException();
                // An exported document and a save have the same directory policy.
                LocalExports.CheckFolder(folder);
#if !VERIFY
                using(var process=Process.Start(new ProcessStartInfo(folder){UseShellExecute=true,Verb="open"})){}
#endif
                hint.Text=exports?"已打开导出目录。进度文件和纪念图保存在这里。":"已打开「小冰的记忆」。搬家前请退出小冰，再复制整个文件夹。";
                hint.ToolTip=folder;
            }catch(Exception){hint.Text="无法打开目录。请从实际安装盘启动小冰，并检查文件夹权限。";}
        }

        void Files()
        {
            var store=host.ProgressStore;
            var banner=Card(Body,0,0,694,138,"#E1F4F6");
            banner.Background=new LinearGradientBrush(Ink("#D7F3EF").Color,Ink("#E6F1FF").Color,14);
            At(Body,Pic(74,4,125),9,4);
            saveHeading=At(Body,Text("",20,teal,true),144,17);
            saveHeading.Name="SaveStatus";
            saveDetail=At(Body,Text("",14,dark,true),145,57);
            saveDetail.Name="SaveStamp";
            saveCopy=At(Body,Text("",13,sub),145,88);
            saveCopy.Name="LatestBackup";saveCopy.Width=367;saveCopy.TextTrimming=TextTrimming.CharacterEllipsis;
            saveNow=Btn(Body,"立即备份",524,21,147,43,delegate{
                bool ok=host.BackupLink();
                RefreshSavePage(true);
                hint.Text=ok?"已保存手动备份，可在「查看与恢复」里找到它。":store.BackupMessage;
                hint.ToolTip=null;
            },"#146867","#FFFFFF");
            Btn(Body,"查看与恢复",524,74,147,42,()=>Leave(35),"#FFFFFF",teal).ToolTip="打开备份列表，选择时间点后仍需确认才会恢复。";
            Card(Body,0,151,694,136,"#EFF4FC");
            At(Body,Text("存档与迁移",16,navy,true),19,166);
            string disk=FilePath.GetPathRoot(FilePath.GetFullPath(store.SaveDirectory)).TrimEnd('\\',':');
            var folder=At(Body,Text((disk.Length==1?disk+" 盘":"本机")+"  ·  小冰的记忆",12,sub),125,170);
            folder.ToolTip=store.SaveDirectory;
            At(Body,Text("导入只会新增一份备份。导出的 JSON 包含日记和待办，不含照片与 AI 连接设置。",13,sub),20,199);
            Btn(Body,"打开存档目录",18,231,157,39,()=>OpenSaveFolder(false),"#D7E8FA",navy);
            exportProgress=Btn(Body,"导出 JSON",185,231,157,39,()=>LocalExport(()=>LocalExports.Progress(host.ExportTo)),"#FFFFFF",navy);
            Btn(Body,"导入 JSON",352,231,157,39,delegate{
                var dialog=new OpenFileDialog{Filter="小冰进度 (*.json)|*.json",Multiselect=false};
                if(dialog.ShowDialog(this)!=true)return;
                bool ok=host.ImportFrom(dialog.FileName);
                RefreshSavePage(true);
                hint.Text=ok?"已导入到备份列表。选择「查看与恢复」可切换进度。":"导入失败，请检查文件格式和存档目录权限。";
                hint.ToolTip=null;
            },"#FFFFFF",navy);
            Btn(Body,"打开导出目录",519,231,157,39,()=>OpenSaveFolder(true),"#FFFFFF",navy);
            At(Body,Text("本机运行状态",15,navy,true),18,305);
            At(Body,monitor,19,341);
            monitor.Width=548;monitor.TextTrimming=TextTrimming.CharacterEllipsis;
            monitor.ToolTip="FPS 统计桌宠每秒更新的画面数。打开面板时会降低刷新频率，同时保留上次互动的采样值。";
            Btn(Body,"贴心设置",570,312,106,40,()=>Leave(14));
            lastTime=0;ResourcesNow();RefreshSavePage(true);sample.Start();
            hint.Text=store.ReadOnly?"当前显示的数值可能不完整。原存档不会被自动覆盖。":"换电脑前，请先退出小冰，再复制整个「小冰的记忆」文件夹。";
        }
    }
}
