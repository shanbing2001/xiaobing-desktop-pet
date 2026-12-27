using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace Xiaobing
{
    internal sealed partial class Desktop
    {
        Forms.ToolStripMenuItem updateCheck, updateAvailable, updateAutomatic;
        DispatcherTimer updateTimer;
        ReleaseInfo updateInfo;
        UpdateWindow updateProgress,checkingWindow;
        CancellationTokenSource checking;
        bool manualCheck;
        bool updateBusy, updateDeferred;
        CancellationTokenSource transfer;
        string updateNotified;

        // Reuse the install-local path guard and atomic write, without opening an AI profile.
        static bool UpdatePreference(bool? enable)
        {
            using (var p = new LlmSettings.LocalPath()) {
                if (!p.Prepare(enable.HasValue)) return true;
                p.FilePath = Path.Combine(Path.GetDirectoryName(p.FilePath), "自动检查更新.dat");
                if (enable.HasValue) {
                    p.Commit(new byte[] { enable.Value ? (byte)'1' : (byte)'0' });
                    return enable.Value;
                }
                using (var handle = LlmSettings.LocalPath.Open(p.FilePath, false, true)) {
                    if (handle == null) return true;
                    using (var stream = new FileStream(handle, FileAccess.Read))
                        return stream.Length == 1 && stream.ReadByte() == '1';
                }
            }
        }

        bool UpdateHost {
            get { return !closing && !retired && !Dispatcher.HasShutdownStarted &&
                Application.Current != null && Application.Current.MainWindow == this; }
        }

        void AddUpdates()
        {
            updateAvailable = new Forms.ToolStripMenuItem { Visible = false };
            updateAvailable.Click += delegate { TrayDo(OfferUpdate, false); };
            updateCheck = new Forms.ToolStripMenuItem("检查更新…", null, delegate { TrayDo(() => CheckUpdates(true), false); });
            updateAutomatic = new Forms.ToolStripMenuItem("自动检查更新", null, delegate { TrayDo(ToggleUpdates, false); });
            updateAutomatic.ToolTipText = "每 6 小时从 GitHub 检查一次，仅在你确认后下载。";
            trayMenu.Items.Add(updateAvailable);
            trayMenu.Items.Add(updateCheck);
            trayMenu.Items.Add(updateAutomatic);
            trayMenu.Items.Add("查看发布页", null, delegate { TrayDo(UpdateWindow.ViewReleases, false); });
            updateCheck.ToolTipText="当前版本 "+UpdateWindow.Current+" · "+ReleaseInfo.Repo;
            tray.BalloonTipClicked += delegate { TrayDo(OfferUpdate, false); };
            updateTimer = new DispatcherTimer(DispatcherPriority.Background);
            updateTimer.Tick += UpdateTick;
            try { updateAutomatic.Checked = UpdatePreference(null); }
            catch { updateAutomatic.Checked = false; }
            ScheduleUpdates();
        }

        void ScheduleUpdates()
        {
            updateTimer.Stop();
            updateTimer.Interval = TimeSpan.FromSeconds(30);
            if (updateAutomatic.Checked) updateTimer.Start();
        }

        void UpdateTick(object sender, EventArgs args)
        {
            updateTimer.Interval = TimeSpan.FromHours(6);
            if (UpdateHost && updateAutomatic.Checked) CheckUpdates(false);
        }

        void StopUpdates()
        {
            if (updateTimer != null) {
                updateTimer.Stop();
                updateTimer.Tick -= UpdateTick;
            }
            updateDeferred = true;
            if(checking!=null)checking.Cancel();
            if(checkingWindow!=null)checkingWindow.Close();
            if(transfer!=null)transfer.Cancel();
            if (updateProgress != null) updateProgress.Close();
        }

        void ToggleUpdates()
        {
            if (!UpdateHost) return;
            bool enabled = !updateAutomatic.Checked;
            if (!enabled && !manualCheck && checking!=null) checking.Cancel();
            try { updateAutomatic.Checked = UpdatePreference(enabled); }
            catch {
                updateAutomatic.Checked = false;
                ScheduleUpdates();
                UpdateMessage("无法保存设置，本次运行已关闭自动检查。请检查安装目录中的「本机设置」是否可写。手动检查仍可用。");
                return;
            }
            ScheduleUpdates();
        }

        void UpdateMessage(string text)
        {
            if (UpdateHost && !screenLocked)
                MessageBox.Show(this, text, "小冰桌宠 · 检查更新", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        void UpdateNotice(string text, string version)
        {
            if (!UpdateHost || screenLocked || Away || meetingAway || buddy.FocusEnd != 0 || buddy.Working) return;
            try { tray.ShowBalloonTip(8000, "小冰桌宠 · 有新版本", text, Forms.ToolTipIcon.Info); updateNotified = version; }
            catch { } // The tray entry remains available when Windows hides notifications.
        }

        void SetUpdateBusy(bool busy, string progress = null)
        {
            updateBusy = busy;
            updateAvailable.Enabled = updateCheck.Enabled = !busy;
            updateCheck.Text = progress ?? "检查更新…";
        }

        void ShowCheckOutcome(string error)
        {
            if (!UpdateHost || screenLocked || Away || meetingAway) return;
            var panel=UpdateWindow.Outcome(error,updateAutomatic.Checked);
            panel.Owner=this;
            panel.ShowDialog();
        }

        void CloseCheckWindow()
        {
            var panel=checkingWindow;
            checkingWindow=null;
            if(panel!=null)panel.Close();
        }

        async void CheckUpdates(bool manual)
        {
            if (!UpdateHost || updateBusy) return;
            SetUpdateBusy(true, "正在检查更新…");
            var source=new CancellationTokenSource();
            checking=source;manualCheck=manual;
            try {
                if(manual) {
                    var panel=UpdateWindow.Checking();
                    panel.Owner=this;checkingWindow=panel;
                    panel.Closed+=delegate {
                        if(checkingWindow!=panel)return;
                        checkingWindow=null;source.Cancel();
                    };
                    panel.Show();
                }
                var info = await Task.Run(() => OnlineUpdate.Check(source.Token));
                CloseCheckWindow();
                if (!UpdateHost || source.IsCancellationRequested || (!manual && !updateAutomatic.Checked)) return;
                updateInfo = info;
                updateAvailable.Visible = info != null;
                updateCheck.ToolTipText="本机 "+UpdateWindow.Current+" · 上次检查 "+DateTime.Now.ToString("HH:mm")+
                    " · "+(info==null?"已是最新":"发现 "+info.Version);
                if (info == null) {
                    updateNotified = null;
                    if (manual) ShowCheckOutcome(null);
                    return;
                }
                updateAvailable.Text = "更新至 " + info.Version + "…";
                if (!manual && updateNotified != info.Version) {
                    UpdateNotice("发现 " + info.Version + "，点击查看更新内容。也可右键托盘图标，选择「更新至 " + info.Version + "」。", info.Version);
                }
            } catch (Exception ex) {
                CloseCheckWindow();
                if(!UpdateHost || source.IsCancellationRequested)return;
                // A removed or invalid release must not remain actionable from an old tray notice.
                updateInfo=null;updateAvailable.Visible=false;updateNotified=null;
                updateCheck.ToolTipText="本机 "+UpdateWindow.Current+" · 上次检查未完成，点击重试";
                if(manual) {
                    string reason=ex is InvalidOperationException?ex.Message:"暂时无法检查 GitHub 正式版，请稍后重试。";
                    try { ShowCheckOutcome(reason); } catch { UpdateMessage(reason); }
                }
                return;
            } finally {
                checking=null;manualCheck=false;source.Dispose();
                if (UpdateHost) SetUpdateBusy(false);
            }
            if (manual) OfferUpdate();
        }

        string UpdateBlocker()
        {
            if (screenLocked || Away || meetingAway) return "请先恢复显示小冰，再从托盘更新。";
            if (buddy.FocusEnd != 0) return "请先完成或结束专注计时，再从托盘更新。";
            // LinkWindow owns its live input, active model request and memory editor.
            // Studio can be hidden and temporarily removed from the Studio field during AI chat.
            if (Extra != null || Settings != null || Journal != null || House != null || Court != null ||
                Studio != null || menu != null || !IsEnabled)
                return "请先等聊天回复结束，保存正在编辑的内容并关闭小冰的其他面板，再从托盘更新。";
            foreach (Window child in OwnedWindows)
                if (child is StudioWindow || child is LinkWindow)
                    return "聊天窗口仍在使用中。请先整理输入并关闭窗口，再从托盘更新。";
            bool drafts = !string.IsNullOrWhiteSpace(Ice.Local.Draft);
            foreach (var slot in Ice.Slots) drafts |= !string.IsNullOrWhiteSpace(slot.Thread.Draft);
            if (drafts) return "还有未发送的聊天草稿。请在陪伴中心的「聊天」里切换到本地和相应的 AI 模型，复制留存后清空输入框，关闭面板再更新。如果确定全部放弃，也可自行退出小冰，重新打开后检查更新。";
            if (storage.ReadOnly || storage.Error || buddy.SaveProblem)
                return "小冰暂时无法安全保存进度。请检查「小冰的记忆」文件夹的写入权限和磁盘空间，再重试。";
            return null;
        }

        void OfferUpdate(){OfferUpdate(false);}

        void OfferUpdate(bool fallback)
        {
            if (!UpdateHost || updateBusy || updateInfo == null || screenLocked) return;
            SetUpdateBusy(true, "查看更新…");
            var info = updateInfo;
            bool started = false;
            try {
                string reason = UpdateBlocker();
                if (reason != null) { UpdateMessage("已发现小冰 " + info.Version + "。\n\n" + reason); return; }
                var offer=UpdateWindow.Offer(info,fallback);
                offer.Owner=this;
                if(offer.ShowDialog()!=true || !UpdateHost)return;
                reason = UpdateBlocker();
                if (reason != null) { UpdateMessage(reason); return; }
                updateDeferred = false;
                SetUpdateBusy(true, "正在下载更新…");
                transfer=new CancellationTokenSource();
                ShowDownload(info);
                var request=transfer;
                var thread = new Thread(() => DownloadUpdate(info,request.Token)) { Name = "Xiaobing.Update" };
                thread.Start();
                started = true;
            } catch {
                UpdateMessage("暂时无法开始更新，请稍后重试。");
            } finally {
                if (!started && UpdateHost) EndDownload();
            }
        }

        void ShowDownload(ReleaseInfo info)
        {
            var window=UpdateWindow.Download(info);
            window.Owner=this;
            window.Closed += delegate {
                if (updateProgress != window) return;
                updateProgress = null;
                updateDeferred = true;
                if(transfer!=null)transfer.Cancel();
                if (UpdateHost) updateCheck.Text = "已暂缓 · 正在清理";
            };
            updateProgress = window;
            window.Show();
        }

        void ReportDownload(CancellationToken token,long current,long total)
        {
            if(token.IsCancellationRequested || Dispatcher.HasShutdownStarted)return;
            Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(delegate {
                if(UpdateHost && updateProgress!=null && transfer!=null &&
                   token==transfer.Token && !token.IsCancellationRequested) updateProgress.Progress(current,total);
            }));
        }

        void EndDownload()
        {
            if(transfer!=null){transfer.Dispose();transfer=null;}
            var window = updateProgress;
            updateProgress = null;
            if (window != null) window.Close();
            SetUpdateBusy(false);
        }

        void DownloadUpdate(ReleaseInfo info,CancellationToken request)
        {
            string folder = null, error = null;
            bool allowFull=false;
            try {
                try { folder = OnlineUpdate.Prepare(info,request,(n,total)=>ReportDownload(request,n,total)); }
                catch (OperationCanceledException) { error="已取消更新。"; }
                catch (ReleaseNetworkError ex) { error=ex.Message;allowFull=info.Patch; }
                catch (InvalidOperationException ex) { error = ex.Message; }
                catch { error = "下载或校验未完成。请检查网络和磁盘空间后再试。"; }
                if (Dispatcher.HasShutdownStarted || Dispatcher.HasShutdownFinished) return;
                Dispatcher.Invoke(DispatcherPriority.Background, new Action(delegate {
                    if (!UpdateHost) return;
                    EndDownload();
                    if (!UpdateHost || updateDeferred) return;
                    if (Away || meetingAway || screenLocked) return;
                    if (allowFull && updateInfo==info && request.IsCancellationRequested==false) {
                        info.Patch=false;
                        OfferUpdate(true);
                        return;
                    }
                    if (error != null || string.IsNullOrEmpty(folder)) { UpdateMessage(error ?? "没有可用的更新文件，请稍后重试。"); return; }
                    string reason = UpdateBlocker();
                    if (reason != null) { UpdateMessage("已暂缓更新。\n\n" + reason); return; }
                    CommitScale();
                    if (!buddy.Book.Bond.Paused) buddy.Book.Bond.LastSeen = DateTime.Now.Ticks;
                    SaveBook();
                    if (storage.ReadOnly || storage.Error || buddy.SaveProblem) {
                        UpdateMessage("存档未能写入，已暂缓更新。请检查文件夹权限和可用空间。");
                        return;
                    }
                    try { OnlineUpdate.Start(folder); }
                    catch (Exception ex) {
                        UpdateMessage(ex is InvalidOperationException ? ex.Message : "无法启动更新助手，请稍后再试。");
                        return;
                    }
                    folder = null; // Ownership passed to the replacement process.
                    retired = true; // The verified save above must be the final write.
                    Close();
                }));
            } catch (OperationCanceledException) { }
            catch (Exception) { /* Owner window can close while the result is being dispatched. */ }
            finally {
                if (folder != null) {
                    try { OnlineUpdate.Discard(folder); } catch { }
                }
            }
        }
    }
}
