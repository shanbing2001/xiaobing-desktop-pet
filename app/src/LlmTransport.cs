using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Xiaobing
{
    internal sealed class LlmException : Exception
    {
        internal LlmException(string text) : base(text) { }
    }

    // All three numbers come from the provider, independently. Zero is a valid count.
    internal sealed class LlmUsage
    {
        internal int Prompt=-1, Completion=-1, Total=-1;
    }

    internal static class LlmTransport
    {
        const int MaxBytes=2*1024*1024, MaxText=65536, MaxInput=131072, MaxEvents=16384;
        const string Bad="服务返回的数据格式异常，请核对接口地址。";
        const string Empty="模型没有返回正文，请检查模型或换个问题。";
        const string TooLong="回复过长，请缩短问题或要求模型简短回答。";
        const string TimedOut="模型回复超时，请稍后再试。";
        const string Protocol="系统不支持所需的 TLS 协议，请检查系统更新。";
        const string Certificate="证书验证失败，请检查系统时间和接口域名。";
        const string Handshake="TLS 握手失败，请检查 HTTPS 地址和代理设置。";
        const string Dns="无法解析接口域名，请检查地址和网络。";
        const string Proxy="代理连接失败，请检查系统代理设置。";
        const string Refused="连接被拒绝，请确认服务已启动且端口正确。";
        const string Interrupted="与模型服务的连接已中断，请检查网络。";
        const string Network="无法连接模型服务，请检查网络和接口地址。";
        const string Internal="请求处理发生内部错误，请重启小冰后再试。";
        static readonly UTF8Encoding Utf8=new UTF8Encoding(false,true);

        static HttpClient NewClient(bool proxy)
        {
            var handler=new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false,
                UseDefaultCredentials=false,UseProxy=proxy};
            return new HttpClient(handler){Timeout=Timeout.InfiniteTimeSpan};
        }
        // Keep connections, never credentials. Loopback services bypass system proxies.
        static readonly Lazy<HttpClient> Remote=new Lazy<HttpClient>(()=>NewClient(true));
        static readonly Lazy<HttpClient> Local=new Lazy<HttpClient>(()=>NewClient(false));

        internal static string Normalize(string url)
        {
            if(string.IsNullOrWhiteSpace(url)||url.Length>2048||url.IndexOfAny(new[]{'\r','\n','\t','?','#','\\'})>=0)return null;
            string value=url.Trim();
            foreach(char c in value)if(char.IsControl(c)||char.IsWhiteSpace(c))return null;
            Uri u;
            if(!Uri.TryCreate(value,UriKind.Absolute,out u) || !u.IsWellFormedOriginalString() ||
                (u.Scheme!="https"&&u.Scheme!="http") || string.IsNullOrEmpty(u.Host) || u.Port==0 ||
                !string.IsNullOrEmpty(u.UserInfo)||!string.IsNullOrEmpty(u.Query)||!string.IsNullOrEmpty(u.Fragment))return null;
            int schemeEnd=value.IndexOf("://",StringComparison.Ordinal);
            if(schemeEnd<0)return null;
            string authority=value.Substring(schemeEnd+3).Split('/')[0];
            if(authority.Contains("@")||authority.EndsWith(":")||authority.Contains("%"))return null;
            if(u.Scheme=="http"){
                IPAddress ip;
                if(!u.Host.Equals("localhost",StringComparison.OrdinalIgnoreCase) &&
                   (!IPAddress.TryParse(u.Host.Trim('[',']'),out ip)||!IPAddress.IsLoopback(ip)))return null;
            }
            string path=u.AbsolutePath.TrimEnd('/');
            if(path=="")path="/v1/chat/completions";
            else if(Regex.IsMatch(path,@"/v[0-9]+(?:\.[0-9]+)?(?:(?:alpha|beta)[0-9]*)?$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant))
                path+="/chat/completions";
            else if(!path.EndsWith("/chat/completions",StringComparison.OrdinalIgnoreCase))
                path=u.AbsolutePath; // Keep explicit custom route and its trailing slash.
            string normalized=u.GetLeftPart(UriPartial.Authority)+path;
            return normalized.Length<=2048?normalized:null;
        }

        internal static Task<string> SendAsync(string endpoint,string model,string key,
            IList<KeyValuePair<string,string>> messages,bool stream,Action<string> partial,CancellationToken cancel)
        {
            return SendAsync(endpoint,model,key,messages,stream,partial,cancel,null,false);
        }

        internal static Task<string> SendAsync(string endpoint,string model,string key,
            IList<KeyValuePair<string,string>> messages,bool stream,Action<string> partial,CancellationToken cancel,
            Action<LlmUsage> usage,bool requestUsage)
        {
            return SendCore(null,endpoint,model,key,messages,stream,partial,cancel,120000,usage,requestUsage);
        }

#if VERIFY
        internal static Task<string> MockAsync(HttpClient client,string endpoint,string model,string key,
            IList<KeyValuePair<string,string>> messages,bool stream,Action<string> partial,CancellationToken cancel,int timeoutMs,
            Action<LlmUsage> usage=null,bool requestUsage=false)
        {
            if(client==null)throw new ArgumentNullException("client");
            return SendCore(client,endpoint,model,key,messages,stream,partial,cancel,timeoutMs,usage,requestUsage);
        }
#endif
        static LlmException Failure(int status)
        {
            string text;
            switch(status){
                case 400: case 422: text="请求参数不受支持，请检查模型名称或关闭流式回复。";break;
                case 401: text="认证失败，请检查 API 密钥。";break;
                case 402: text="账户余额不足，请检查服务商的计费设置。";break;
                case 403: text="没有访问权限，请检查模型授权。";break;
                case 404: text="未找到接口或模型，请核对地址和模型名。";break;
                case 407: text="代理要求认证，请检查系统代理设置。";break;
                case 408: case 504: text="服务请求超时，请稍后再试。";break;
                case 413: text="消息太长，请缩短内容或清空上下文。";break;
                case 429: text="请求过于频繁或额度已用完，请稍后再试。";break;
                default:
                    text=status>=500?"模型服务暂时不可用，请稍后再试。":
                        status>=300&&status<400?"接口要求重定向，请直接填写最终地址。":"服务未接受请求，请检查接口配置。";break;
            }
            return new LlmException(text+"（"+status+"）");
        }
        // HttpClient frequently wraps WebException in HttpRequestException and
        // SocketException in IOException. Only a fixed local hint may escape.
        static string ConnectionHint(Exception error)
        {
            string fallback=Internal;
            for(var e=error;e!=null;e=e.InnerException){
                var web=e as WebException;
                if(web!=null){
                    switch(web.Status){
                        case WebExceptionStatus.TrustFailure:return Certificate;
                        case WebExceptionStatus.ProxyNameResolutionFailure:
                        case WebExceptionStatus.RequestProhibitedByProxy:return Proxy;
                        case WebExceptionStatus.NameResolutionFailure:return Dns;
                        case WebExceptionStatus.Timeout:return TimedOut;
                        case WebExceptionStatus.ServerProtocolViolation:return Bad;
                        case WebExceptionStatus.MessageLengthLimitExceeded:return TooLong;
                        case WebExceptionStatus.SecureChannelFailure:fallback=Handshake;break;
                        case WebExceptionStatus.ConnectionClosed:case WebExceptionStatus.KeepAliveFailure:
                        case WebExceptionStatus.PipelineFailure:case WebExceptionStatus.ReceiveFailure:
                        case WebExceptionStatus.SendFailure:fallback=Interrupted;break;
                    }
                }
                var socket=e as SocketException;
                if(socket!=null){
                    switch(socket.SocketErrorCode){
                        case SocketError.HostNotFound:case SocketError.NoData:
                        case SocketError.NoRecovery:case SocketError.TryAgain:return Dns;
                        case SocketError.ConnectionRefused:return Refused;
                        case SocketError.TimedOut:return TimedOut;
                        case SocketError.ConnectionAborted:case SocketError.ConnectionReset:
                        case SocketError.NetworkReset:case SocketError.Shutdown:
                        case SocketError.NotConnected:return fallback==Handshake?Handshake:Interrupted;
                    }
                }
                if(e is TimeoutException || e is OperationCanceledException)return TimedOut;
                // Some framework versions only identify an invalid SSL option
                // by its parameter name. Never forward the exception or its text.
                string text=e.Message??"";
                if(Contains(text,"SslProtocolType") || Contains(text,"SslProtocols") ||
                   Contains(text,"SecurityProtocolType") || Contains(text,"security protocol") ||
                   Contains(text,"安全协议"))return Protocol;
                if(e is AuthenticationException || web!=null || e is HttpRequestException || e is IOException){
                    if(Contains(text,"remote certificate") || Contains(text,"certificate validation") ||
                       Contains(text,"证书") || e is AuthenticationException && Contains(text,"certificate"))return Certificate;
                    if(Contains(text,"proxy authentication required") || Contains(text,"代理服务器"))return Proxy;
                    if(e is AuthenticationException || Contains(text,"SSL/TLS") ||
                       Contains(text,"TLS handshake") || Contains(text,"SSL connection") ||
                       Contains(text,"安全通道") || Contains(text,"握手失败"))fallback=Handshake;
                }
                if(e is IOException && fallback!=Handshake)fallback=Interrupted;
                if(fallback==Internal && (web!=null || socket!=null || e is HttpRequestException))fallback=Network;
            }
            return fallback;
        }
        static bool Contains(string text,string token){return text.IndexOf(token,StringComparison.OrdinalIgnoreCase)>=0;}
        static byte[] Payload(string model,IList<KeyValuePair<string,string>> messages,bool stream,bool requestUsage)
        {
            if(string.IsNullOrWhiteSpace(model)||model.Length>256||Regex.IsMatch(model,@"[\x00-\x1f\x7f]"))
                throw new LlmException("请填写有效的模型名称。");
            if(messages==null||messages.Count==0||messages.Count>128)
                throw new LlmException("请检查消息数量或清空上下文。");
            int remaining=MaxInput;
            var list=new List<object>();
            foreach(var m in messages){
                if(string.IsNullOrEmpty(m.Key)||m.Key.Length>32||!Regex.IsMatch(m.Key,@"\A[a-zA-Z_]+\z")||m.Value==null)
                    throw new LlmException("消息格式不正确，请重新输入。");
                if(m.Value.Length>remaining)throw new LlmException("消息太长，请缩短内容或清空上下文。");
                remaining-=m.Value.Length;
                list.Add(new{role=m.Key,content=m.Value});
            }
            // Omit unsupported fields entirely for older gateways. Never retry a billed request.
            object request=stream&&requestUsage
                ?(object)new{model=model.Trim(),messages=list,stream=stream,stream_options=new{include_usage=true}}
                :new{model=model.Trim(),messages=list,stream=stream};
            var body=new JavaScriptSerializer().Serialize(request);
            try{return Utf8.GetBytes(body);}catch(EncoderFallbackException){throw new LlmException("消息中有无效字符，请重新输入。");}
        }
        static async Task<string> SendCore(HttpClient mock,string endpoint,string model,string key,
            IList<KeyValuePair<string,string>> messages,bool stream,Action<string> partial,CancellationToken cancel,int timeoutMs,
            Action<LlmUsage> usage,bool requestUsage)
        {
            cancel.ThrowIfCancellationRequested();
            string url=Normalize(endpoint);
            if(url==null) throw new LlmException("请填写有效的 HTTPS 接口或本机 HTTP 地址。");
            key=key??"";
            if(key.Length>4096||Regex.IsMatch(key,@"[^\x21-\x7e]"))throw new LlmException("密钥格式不正确，请检查空格和换行。");
            using(var lifetime=CancellationTokenSource.CreateLinkedTokenSource(cancel)){
                lifetime.CancelAfter(timeoutMs);
                var ct=lifetime.Token;
                var reader=new Reply(stream?partial:null,ct);
                string result;
                try{
                    var stopped=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    using(ct.Register(()=>stopped.TrySetResult(true)))
                    using(var request=new HttpRequestMessage(HttpMethod.Post,url)){
                        request.Content=new ByteArrayContent(Payload(model,messages,stream,requestUsage));
                        request.Content.Headers.ContentType=new MediaTypeHeaderValue("application/json"){CharSet="utf-8"};
                        request.Headers.ExpectContinue=false;
                        if(key.Length>0)request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",key);
                        if(stream) request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
                        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        var client=mock??(request.RequestUri.IsLoopback?Local.Value:Remote.Value);
                        // Exactly one call. No retries, automatic fallback, redirects or response-body diagnostics.
                        ct.ThrowIfCancellationRequested();
                        var headers=client.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,ct);
                        await AwaitRead(headers,stopped.Task,ct).ConfigureAwait(false);
                        using(var response=await headers.ConfigureAwait(false)){
                            ct.ThrowIfCancellationRequested();
                            if(!response.IsSuccessStatusCode)throw Failure((int)response.StatusCode);
                            if(response.Content==null)throw new LlmException(Empty);
                            if(response.Content.Headers.ContentLength>MaxBytes)throw new LlmException(TooLong);
                            // Framework streams can ignore ReadAsync's cancellation token once blocked in a socket read.
                            var open=response.Content.ReadAsStreamAsync();
                            await AwaitRead(open,stopped.Task,ct).ConfigureAwait(false);
                            using(var input=await open.ConfigureAwait(false)){
                                var buffer=new byte[8192]; var text=new char[Utf8.GetMaxCharCount(buffer.Length)];
                                var decoder=Utf8.GetDecoder(); int total=0;
                                while(!reader.Done){
                                    ct.ThrowIfCancellationRequested();
                                    var read=input.ReadAsync(buffer,0,buffer.Length,ct);
                                    await AwaitRead(read,stopped.Task,ct).ConfigureAwait(false);
                                    int n=await read.ConfigureAwait(false);
                                    if((total+=n)>MaxBytes)throw new LlmException(TooLong);
                                    int length=decoder.GetChars(buffer,0,n,text,0,n==0);
                                    reader.Feed(text,length);
                                    if(n==0)break;
                                }
                                ct.ThrowIfCancellationRequested();
                                result=reader.Finish();
                            }
                        }
                    }
                    ct.ThrowIfCancellationRequested();
                }catch(Exception ex){
                    cancel.ThrowIfCancellationRequested();
                    if(ct.IsCancellationRequested||ex is OperationCanceledException)throw new LlmException(TimedOut);
                    if(ex is LlmException)throw;
                    if(ex is DecoderFallbackException)throw new LlmException(Bad);
                    throw new LlmException(ConnectionHint(ex));
                }
                // Publish once, only after a complete answer and successful resource cleanup.
                if(usage!=null)usage(reader.Counts);
                return result;
            }
        }
        static async Task AwaitRead(Task operation,Task stopped,CancellationToken ct)
        {
            if(!operation.IsCompleted&&await Task.WhenAny(operation,stopped).ConfigureAwait(false)!=operation){
                ObserveAbandoned(operation);
                ct.ThrowIfCancellationRequested();
            }
        }
        static void ObserveAbandoned(Task operation){
            // A handler can finish later even after it was asked to cancel.
            operation.ContinueWith(t=>{
                if(t.IsFaulted){var ignored=t.Exception;return;}
                if(t.IsCanceled)return;
                var reply=t as Task<HttpResponseMessage>;
                if(reply!=null&&reply.Result!=null)reply.Result.Dispose();
            },CancellationToken.None,TaskContinuationOptions.None,TaskScheduler.Default);
        }

        sealed class Reply
        {
            readonly JavaScriptSerializer codec=new JavaScriptSerializer{MaxJsonLength=MaxBytes,RecursionLimit=32};
            readonly StringBuilder line=new StringBuilder(),data=new StringBuilder(),answer=new StringBuilder();
            readonly Action<string> notify;
            readonly Stopwatch clock=Stopwatch.StartNew();
            readonly CancellationToken token;
            int mode,events,reported; bool cr,finished,hasJson;
            string pending="",hidden="";
            internal bool Done {get;private set;}
            internal readonly LlmUsage Counts=new LlmUsage();
            internal Reply(Action<string> callback,CancellationToken cancel){notify=callback;token=cancel;}
            internal void Feed(char[] text,int count){
                for(int i=0;i<count&&!Done;i++){
                    char c=text[i];
                    if(mode==0){
                        if(char.IsWhiteSpace(c)||c=='\uFEFF')continue;
                        if(c=='{')mode=1;
                        else if(c==':'||c=='d'||c=='e'||c=='i'||c=='r')mode=2;
                        else throw new LlmException(Bad);
                    }
                    if(mode==1){line.Append(text,i,count-i);return;}
                    if(c=='\r'||c=='\n'){
                        if(!cr||c!='\n')Line();
                        cr=c=='\r';
                    }else{cr=false;line.Append(c);}
                }
            }
            void Line(){
                if(line.Length==0){Dispatch();return;}
                string field=line.ToString();line.Clear();
                if(!field.StartsWith("data:",StringComparison.Ordinal))return;
                string value=field.Substring(5);
                if(value.StartsWith(" ",StringComparison.Ordinal))value=value.Substring(1);
                if(data.Length>0){
                    // Some compatible gateways omit the blank separator between complete chunks.
                    if((value.StartsWith("{",StringComparison.Ordinal)||value.Trim()=="[DONE]")&&data[data.Length-1]=='}')Dispatch();
                    else data.Append('\n');
                }
                if(value.Trim()=="[DONE]"){Dispatch();Done=true;return;}
                data.Append(value);
            }
            void Dispatch(){
                if(data.Length==0||Done)return;
                string raw=data.ToString().Trim(); data.Clear();
                if(raw.Length!=0)Parse(raw);
            }
            static object Get(object src,string name){
                var dict=src as IDictionary<string,object>;object v;
                return dict!=null&&dict.TryGetValue(name,out v)?v:null;
            }
            static void ReadCount(object value,ref int dest){
                if(value is int&&(int)value>=0)dest=(int)value;
                else if(value is long&&(long)value>=0&&(long)value<=int.MaxValue)dest=(int)(long)value;
            }
            void ReadUsage(object block){
                // Provider snapshots are cumulative. Never add them or infer a missing total.
                ReadCount(Get(block,"prompt_tokens"),ref Counts.Prompt);
                ReadCount(Get(block,"completion_tokens"),ref Counts.Completion);
                ReadCount(Get(block,"total_tokens"),ref Counts.Total);
            }
            void Parse(string raw){
                token.ThrowIfCancellationRequested();
                if(++events>MaxEvents)throw new LlmException(TooLong);
                object obj;
                try{obj=codec.DeserializeObject(raw);}catch(Exception){throw new LlmException(Bad);}
                if(Get(obj,"error")!=null)throw new LlmException("服务返回错误，请检查模型和接口配置。");
                object usage=Get(obj,"usage");
                if(usage!=null)ReadUsage(usage);
                if(mode==2&&usage is IDictionary<string,object>&&Get(obj,"choices")==null){
                    hasJson=true;return;
                }
                var choices=Get(obj,"choices") as IList;
                if(choices==null)throw new LlmException(Bad);
                hasJson=true;
                if(choices.Count==0)return;
                object choice=choices[0];
                if(!(choice is IDictionary<string,object>))throw new LlmException(Bad);
                if(Get(choice,"finish_reason")!=null)finished=true;
                var objMessage=Get(choice,"delta")??Get(choice,"message");
                if(objMessage==null&&!finished)throw new LlmException(Bad);
                object content=Get(objMessage,"content");
                if(content==null)return;
                if(content is string)Append((string)content);
                else if(content is IList){
                    foreach(var part in (IList)content){
                        var kind=Get(part,"type") as string;
                        if(kind!=null&&kind!="text"&&kind!="output_text")continue;
                        string s=part as string??Get(part,"text") as string;
                        if(s!=null)Append(s);
                    }
                }else throw new LlmException(Bad);
                Report(false);
            }
            // Providers can put reasoning in separate fields (never read) or in tags split across deltas.
            static readonly string[] opens={"<think>","<thinking>","<reasoning>"};
            void Append(string value){
                foreach(char c in value){
                    if(c=='<'&&pending.Length>0){if(hidden=="")answer.Append(pending);pending="";}
                    if(c=='<'||pending!=""){
                        pending+=c;
                        if(hidden!=""){
                            if(hidden.Equals(pending,StringComparison.OrdinalIgnoreCase)){hidden="";pending="";}
                            else if(!hidden.StartsWith(pending,StringComparison.OrdinalIgnoreCase))pending="";
                        }else{
                            bool possible=false;
                            foreach(var tag in opens){
                                if(!tag.StartsWith(pending,StringComparison.OrdinalIgnoreCase))continue;
                                possible=true;
                                if(tag.Length==pending.Length){hidden="</"+tag.Substring(1);pending="";}
                                break;
                            }
                            if(!possible){answer.Append(pending);pending="";}
                        }
                    }else if(hidden=="")answer.Append(c);
                    if(answer.Length>MaxText)throw new LlmException(TooLong);
                }
            }
            void Report(bool last){
                if(notify==null||answer.Length==reported||(!last&&reported>0&&clock.ElapsedMilliseconds<60))return;
                token.ThrowIfCancellationRequested();
                reported=answer.Length;clock.Restart();notify(answer.ToString());
            }
            internal string Finish(){
                if(mode==1)Parse(line.ToString());
                if(mode==2&&!Done){if(line.Length>0)Line();Dispatch();}
                if(mode==2&&!hasJson&&!Done)throw new LlmException(Bad);
                if(hidden=="")answer.Append(pending);
                if(answer.Length>MaxText)throw new LlmException(TooLong);
                string result=answer.ToString();
                if(string.IsNullOrWhiteSpace(result))throw new LlmException(Empty);
                if(mode==2&&!Done&&!finished)throw new LlmException("流式回复中断，请检查网络或关闭流式回复。");
                Report(true);return result;
            }
        }
    }
}
