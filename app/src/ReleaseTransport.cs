using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading;

namespace Xiaobing {
    internal sealed class ReleaseNetworkError : InvalidOperationException {
        internal readonly bool Retry;
        internal ReleaseNetworkError(string message,bool retry=false):base(message){Retry=retry;}
    }

    // GitHub redirects the latest attachment to a version tag, then to a CDN.
    // Retain that tag, never CDN query parameters or credentials, for comparison.
    internal static class ReleaseTransport {
        internal static bool Allowed(Uri uri) {
            return uri!=null && uri.IsAbsoluteUri && uri.Scheme=="https" && uri.IsDefaultPort &&
                uri.UserInfo.Length==0 && uri.Fragment.Length==0 &&
                ((uri.Host=="github.com" && uri.AbsoluteUri.StartsWith(ReleaseInfo.Feed,StringComparison.Ordinal)) ||
                uri.Host=="release-assets.githubusercontent.com" || uri.Host=="objects.githubusercontent.com" ||
                uri.Host=="github-releases.githubusercontent.com");
        }
        internal static string ManifestTag(Uri location) {
            string start=ReleaseInfo.Feed+"download/v",end="/"+ReleaseInfo.ManifestName;
            if(!Allowed(location)||!location.AbsoluteUri.StartsWith(start,StringComparison.Ordinal)||
               !location.AbsoluteUri.EndsWith(end,StringComparison.Ordinal)||location.AbsoluteUri.Length<=start.Length+end.Length)
                throw ReleaseInfo.Error("GitHub 没有返回小冰的正式版本标签。请稍后重试，或从托盘查看发布页。");
            string version=location.AbsoluteUri.Substring(start.Length,location.AbsoluteUri.Length-start.Length-end.Length);
            return ReleaseInfo.Number(version).ToString(3);
        }
        internal static string Fetch(string url,Stream output,long max,CancellationToken token,Action<long,long> progress) {
            ReleaseInfo.Require(max>0 && max<=ReleaseInfo.Limit && output.CanSeek && output.Position==0 && output.Length==0);
            for(int attempt=0;;attempt++) {
                token.ThrowIfCancellationRequested();
                try { return Transfer(url,output,max,token,progress); }
                catch(ReleaseNetworkError e) {
                    if(!e.Retry || attempt!=0)throw;
                    // Retry only a connection that failed before any payload arrived.
                    if(output.Length!=0)throw;
                    if(token.WaitHandle.WaitOne(900))token.ThrowIfCancellationRequested();
                }
            }
        }
        static string Transfer(string url,Stream output,long max,CancellationToken token,Action<long,long> progress) {
            bool manifest=url==ReleaseInfo.ManifestUrl;
            string version=null;
            var uri=new Uri(url);
            var watch=Stopwatch.StartNew();
            try {
                for(int i=0;i<6;i++) {
                    ReleaseInfo.Require(Allowed(uri));
                    if(i==0)ReleaseInfo.Require(uri.Host=="github.com" && (manifest ||
                        uri.AbsoluteUri.StartsWith(ReleaseInfo.Feed+"download/v",StringComparison.Ordinal)));
                    var req=(HttpWebRequest)WebRequest.Create(uri);
                    req.UserAgent="Xiaobing-Desktop-Update";
                    req.AllowAutoRedirect=false;req.Credentials=null;req.PreAuthenticate=false;
                    req.Timeout=manifest?10000:25000;req.ReadWriteTimeout=20000;
                    req.CachePolicy=new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
                    token.ThrowIfCancellationRequested();
                    using(token.Register(req.Abort))
                    using(var response=(HttpWebResponse)req.GetResponse()) {
                        int status=(int)response.StatusCode;
                        if(status==301||status==302||status==303||status==307||status==308) {
                            string next=response.Headers["Location"];
                            if(String.IsNullOrWhiteSpace(next))throw new IOException();
                            uri=new Uri(uri,next);
                            if(manifest && i==0)version=ManifestTag(uri);
                            else if(uri.Host=="github.com")
                                ReleaseInfo.Require(manifest?version==ManifestTag(uri):uri.AbsoluteUri==url);
                            continue;
                        }
                        token.ThrowIfCancellationRequested();
                        ReleaseInfo.Require(status==200 && (!manifest || version!=null));
                        if(response.ContentLength>max||(!manifest&&response.ContentLength>=0&&response.ContentLength!=max))
                            throw ReleaseInfo.Error("文件大小与发布清单不一致，已停止更新。请稍后重新检查。");
                        using(var stream=response.GetResponseStream()) {
                            var buffer=new byte[81920];long count=0,lastReport=-100;
                            while(true) {
                                token.ThrowIfCancellationRequested();
                                int n=stream.Read(buffer,0,buffer.Length);
                                if(n==0)break;
                                count+=n;
                                ReleaseInfo.Require(count<=max);
                                if(watch.Elapsed.TotalSeconds>(manifest?40:900))throw new IOException();
                                output.Write(buffer,0,n);
                                if(progress!=null && (count==max || watch.ElapsedMilliseconds-lastReport>=100)) {
                                    progress(count,max);lastReport=watch.ElapsedMilliseconds;
                                }
                            }
                            if(count==0 || (response.ContentLength>=0 && count!=response.ContentLength) ||
                                (!manifest && count!=max))throw new IOException();
                            return version;
                        }
                    }
                }
                throw ReleaseInfo.Error("GitHub 跳转次数过多，已停止更新。");
            } catch(WebException e) {
                var response=e.Response as HttpWebResponse;
                int code=response==null?0:(int)response.StatusCode;
                if(response!=null)response.Close();
                token.ThrowIfCancellationRequested();
                if(code==404)throw new ReleaseNetworkError(manifest?
                    "最新正式版还没有更新清单。请从托盘查看发布页，当前版本可以继续使用。":
                    "GitHub 暂时找不到所需的下载文件。请稍后重新检查。");
                if(code==403||code==429)throw new ReleaseNetworkError("GitHub 暂时限制了请求，请稍后再试。");
                if(e.Status==WebExceptionStatus.TrustFailure||e.Status==WebExceptionStatus.SecureChannelFailure)
                    throw ReleaseInfo.Error("无法验证与 GitHub 的安全连接。请检查系统日期和网络后重试。");
                throw new ReleaseNetworkError("暂时连不上 GitHub。请检查网络并稍后重试，小冰可以继续使用。",
                    code==0||code==408||code>=500);
            } catch(IOException) {
                token.ThrowIfCancellationRequested();
                throw new ReleaseNetworkError("下载中断，请检查网络和可用空间后重试。原程序未被更改。");
            }
        }
    }
}
