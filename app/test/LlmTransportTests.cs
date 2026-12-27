using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Xiaobing
{
    // No real HttpClientHandler is used. Every request ends at this in-memory stub.
    internal static class LlmTransportTests
    {
        const string Endpoint="https://chat.example.invalid", Secret="FAKE-TRANSPORT-TEST";
        static readonly KeyValuePair<string,string>[] Messages={
            new KeyValuePair<string,string>("system","系统"),
            new KeyValuePair<string,string>("user","你好\"!\n"),
            new KeyValuePair<string,string>("assistant","你好"),
            new KeyValuePair<string,string>("user","🐾")};
        static int checks;
        static void Check(bool value,string label){
            if(!value)throw new InvalidOperationException("LlmTransport assertion: "+label);
            checks++;
        }
        sealed class Fake : HttpMessageHandler
        {
            internal int Calls,Status=200;
            internal string Text="",Url,Auth,Body,Method,ContentType;
            internal Stream Input;
            internal bool Throw;
            internal Exception Error;
            internal Task<HttpResponseMessage> Delayed;
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token){
                Calls++;
                Url=request.RequestUri.AbsoluteUri;
                Auth=request.Headers.Authorization==null?"":request.Headers.Authorization.ToString();
                Method=request.Method.Method;ContentType=request.Content.Headers.ContentType.MediaType;
                Body=request.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                if(Throw)throw new HttpRequestException("network secret "+Secret);
                if(Error!=null)throw Error;
                if(Delayed!=null)return Delayed;
                var response=new HttpResponseMessage((HttpStatusCode)Status);
                response.Content=Input!=null?(HttpContent)new StreamContent(Input):new StringContent(Text,Encoding.UTF8,"application/json");
                response.Headers.Location=new Uri("https://redirect.example.invalid/"+Secret);
                return Task.FromResult(response);
            }
        }
        sealed class Fragments : MemoryStream
        {
            internal bool Stall;
            internal Exception Error;
            internal Fragments(byte[] bytes):base(bytes){}
            public override Task<int> ReadAsync(byte[] buffer,int offset,int count,CancellationToken token){
                if(Error!=null&&Position==Length)throw Error;
                if(Stall&&Position==Length)return new TaskCompletionSource<int>().Task;
                return Task.FromResult(Read(buffer,offset,Math.Min(1,count)));
            }
        }
        static string Call(HttpClient client,Action<string> progress=null,bool stream=true,string key=Secret,
                           CancellationToken cancel=default(CancellationToken),int timeout=5000,string endpoint=Endpoint,
                           IList<KeyValuePair<string,string>> messages=null,Action<LlmUsage> usage=null,bool requestUsage=false){
            return LlmTransport.MockAsync(client,endpoint,"model-name",key,messages??Messages,stream,progress,cancel,timeout,usage,requestUsage).GetAwaiter().GetResult();
        }
        static void Rejected(Action act,string part){
            try{act();}catch(LlmException ex){
                Check(ex.Message.Contains(part)&&!ex.Message.Contains(Secret)&&!ex.Message.Contains("example.invalid")&&ex.InnerException==null,"sanitized "+part);
                return;
            }
            throw new InvalidOperationException("Expected error "+part);
        }
        static string Delta(string text){
            return "data: "+new JavaScriptSerializer().Serialize(new{choices=new[]{new{delta=new{content=text}}}})+"\r\n\r\n";
        }
        static void ConnectionFailures(){
            const string diagnostic=Endpoint+"/private "+Secret;
            var fake=new Fake();
            using(var client=new HttpClient(fake)){
                int usage=0;
                Action<Exception,string> fails=(error,hint)=>{
                    int calls=fake.Calls;
                    fake.Error=error;
                    Rejected(()=>Call(client,usage:x=>usage++),hint);
                    Check(fake.Calls==calls+1&&usage==0,"no retry or usage "+hint);
                };
                fails(new ArgumentOutOfRangeException("SslProtocolType",diagnostic),"TLS 协议");
                fails(new TypeInitializationException("client",new NotSupportedException(diagnostic+" SecurityProtocolType")),"TLS 协议");
                fails(new HttpRequestException(diagnostic,new WebException(diagnostic,WebExceptionStatus.TrustFailure)),"证书验证");
                fails(new HttpRequestException(diagnostic,new AuthenticationException("remote certificate "+diagnostic)),"证书验证");
                fails(new WebException(diagnostic,new AuthenticationException("远程证书 "+diagnostic),WebExceptionStatus.SecureChannelFailure,null),"证书验证");
                fails(new HttpRequestException(diagnostic,new WebException(diagnostic,WebExceptionStatus.SecureChannelFailure)),"TLS 握手");
                fails(new WebException(diagnostic,new SocketException((int)SocketError.ConnectionReset),WebExceptionStatus.SecureChannelFailure,null),"TLS 握手");
                fails(new IOException("SSL/TLS "+diagnostic),"TLS 握手");
                fails(new AuthenticationException(diagnostic),"TLS 握手");
                fails(new WebException(diagnostic,WebExceptionStatus.ServerProtocolViolation),"格式");
                fails(new WebException(diagnostic,WebExceptionStatus.MessageLengthLimitExceeded),"过长");
                fails(new WebException(diagnostic,WebExceptionStatus.NameResolutionFailure),"域名");
                fails(new WebException(diagnostic,new SocketException((int)SocketError.HostNotFound),WebExceptionStatus.ProxyNameResolutionFailure,null),"代理");
                fails(new WebException(diagnostic,WebExceptionStatus.RequestProhibitedByProxy),"代理");
                fails(new HttpRequestException("Proxy Authentication Required "+diagnostic),"代理");
                fails(new HttpRequestException(diagnostic,new SocketException((int)SocketError.HostNotFound)),"域名");
                fails(new HttpRequestException(diagnostic,new WebException(diagnostic,
                    new SocketException((int)SocketError.ConnectionRefused),WebExceptionStatus.ConnectFailure,null)),"拒绝");
                fails(new WebException(diagnostic,WebExceptionStatus.ReceiveFailure),"中断");
                fails(new IOException(diagnostic,new SocketException((int)SocketError.ConnectionReset)),"中断");
                fails(new WebException(diagnostic,WebExceptionStatus.Timeout),"超时");
                fails(new HttpRequestException(diagnostic,new SocketException((int)SocketError.TimedOut)),"超时");
                fails(new HttpRequestException(diagnostic),"网络");
                fails(new InvalidOperationException(diagnostic),"内部错误");
                fake.Error=null;
                var failed=new TaskCompletionSource<HttpResponseMessage>();
                failed.SetException(new HttpRequestException(diagnostic,new NotSupportedException("SslProtocolType "+diagnostic)));
                fake.Delayed=failed.Task;int previous=fake.Calls;
                Rejected(()=>Call(client,stream:false,usage:x=>usage++),"TLS 协议");
                Check(fake.Calls==previous+1&&usage==0,"asynchronous protocol failure not retried");
                fake.Delayed=null;fake.Status=407;Rejected(()=>Call(client),"代理");
                int before=fake.Calls;string partial="";
                fake.Status=200;
                fake.Input=new Fragments(Encoding.UTF8.GetBytes(Delta("部分内容"))){Error=new IOException(diagnostic)};
                Rejected(()=>Call(client,x=>partial=x,usage:x=>usage++),"中断");
                Check(partial=="部分内容"&&fake.Calls==before+1&&usage==0,"broken response stream not retried");
            }
        }
        static void Addresses(){
            string full=Endpoint+"/v1/chat/completions";
            foreach(string url in new[]{Endpoint,Endpoint+"/",Endpoint+"/v1",Endpoint+"/v1/",full,full+"/"," "+full+" "})
                Check(LlmTransport.Normalize(url)==full,"normalize "+url);
            Check(LlmTransport.Normalize(Endpoint+"/proxy/v2")==Endpoint+"/proxy/v2/chat/completions","nested v2");
            foreach(string path in new[]{"/api/v1","/v1beta","/v1alpha2","/v1.1","/openai/v4"}){
                string normalized=LlmTransport.Normalize(Endpoint+path+"/");
                Check(normalized==Endpoint+path+"/chat/completions"&&LlmTransport.Normalize(normalized)==normalized,"versioned route "+path);
            }
            foreach(string url in new[]{Endpoint+"/custom",Endpoint+"/custom/",Endpoint+"/chat/completions",
                "http://localhost:8077/test","http://[::1]:8080/test","http://127.0.0.1:9999/test"})
                Check(LlmTransport.Normalize(url)==new Uri(url).AbsoluteUri,"preserve "+url);
            foreach(string url in new[]{null,"","x","file:///a","ftp://a","https://","https:opaque","http://api.invalid/",
                "http://localhost.example.invalid/","http://192.168.1.1/","https://user@api.invalid","https://@api.invalid/",
                "https://a:b@api.invalid/",Endpoint+"?apikey=bad",Endpoint+"?",Endpoint+"#state",Endpoint+"#",
                Endpoint+"\r\nInjected:x","https://host:0","https://host:88888","https://a b","https:\\bad\\path"})
                Check(LlmTransport.Normalize(url)==null,"unsafe address "+url);
        }
        static void Usage(){
            const string counters="{\"prompt_tokens\":12,\"completion_tokens\":3,\"total_tokens\":17}";
            const string message="\"choices\":[{\"message\":{\"content\":\"好\"}}]";
            const string done="data: [DONE]\n\n";
            var fake=new Fake();
            using(var client=new HttpClient(fake)){
                int seen=0;LlmUsage result=null;
                Action<LlmUsage> save=x=>{seen++;result=x;};
                foreach(bool request in new[]{false,true}){
                    fake.Text="{"+message+",\"usage\":"+counters+"}";seen=0;
                    Check(Call(client,stream:false,usage:save,requestUsage:request)=="好"&&seen==1,"JSON callback before await");
                    Check(result.Prompt==12&&result.Completion==3&&result.Total==17,"provider total is authoritative");
                    Check(!fake.Body.Contains("stream_options")&&!fake.Body.Contains("include_usage"),"no stream_options on regular calls");
                    foreach(string prefix in new[]{"\"choices\":[],",""}){
                        string wire=Delta("好")+"data: {"+prefix+"\"usage\":"+counters+"}\n\n"+done;
                        fake.Input=new Fragments(Encoding.UTF8.GetBytes(wire));
                        seen=0;int calls=fake.Calls;bool early=false;
                        Check(Call(client,x=>{early|=seen!=0;},usage:save,requestUsage:request)=="好"&&seen==1&&!early,"usage-only final event");
                        Check(result.Total==17&&result.Prompt==12&&result.Completion==3,"SSE usage parsed even when opt-out");
                        var body=(IDictionary)new JavaScriptSerializer().DeserializeObject(fake.Body);
                        Check(request?((IDictionary)body["stream_options"])["include_usage"].Equals(true):!body.Contains("stream_options"),"exact include_usage switch");
                        Check(fake.Calls==calls+1,"one request only");
                        fake.Input=null;
                    }
                }
                fake.Text=Delta("好")+"data: {\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":2}}\n\n"+
                    "data: {\"usage\":{\"prompt_tokens\":5,\"completion_tokens\":-4,\"total_tokens\":7}}\n\n"+done;
                seen=0;Call(client,usage:save);
                Check(seen==1&&result.Prompt==5&&result.Completion==2&&result.Total==7,"cumulative snapshots not summed, invalid field ignored");
                fake.Text="{"+message+",\"usage\":{\"prompt_tokens\":0,\"completion_tokens\":6}}";
                Call(client,stream:false,usage:save);
                Check(result.Prompt==0&&result.Completion==6&&result.Total==-1,"zero is valid, no inferred total");
                foreach(string bad in new[]{"null","{}","false","{\"prompt_tokens\":\"4\",\"completion_tokens\":2.5,\"total_tokens\":true}",
                    "{\"prompt_tokens\":-24,\"completion_tokens\":-1,\"total_tokens\":2147483648}"}){
                    fake.Text="{"+message+",\"usage\":"+bad+"}";seen=0;
                    Call(client,stream:false,usage:save);
                    Check(seen==1&&result.Prompt==-1&&result.Completion==-1&&result.Total==-1,"invalid/absent usage remains unknown");
                }
                fake.Text=Delta("好")+done;seen=0;Call(client,usage:save,requestUsage:true);
                Check(seen==1&&result.Total==-1&&result.Prompt==-1&&result.Completion==-1,"no leak from previous request");
                fake.Text=Delta("好")+"data: {\"usage\":"+counters+"}\n\n";seen=0;
                Rejected(()=>Call(client,usage:save),"中断");
                fake.Text+="data: {\"error\":{\"message\":\"ignore\"}}\n\n";
                Rejected(()=>Call(client,usage:save),"服务返回错误");
                fake.Text="data: {\"usage\":"+counters+"}\n\n"+done;
                Rejected(()=>Call(client,usage:save),"正文");
                fake.Status=400;int n=fake.Calls;
                Rejected(()=>Call(client,usage:save,requestUsage:true),"400");
                Check(fake.Calls==n+1&&seen==0,"unsupported usage not retried and failed responses unreported");
                fake.Status=200;
                var hang=new TaskCompletionSource<HttpResponseMessage>();fake.Delayed=hang.Task;
                Rejected(()=>Call(client,usage:save,timeout:80),"超时");
                hang.SetCanceled();fake.Delayed=null;
                using(var cancel=new CancellationTokenSource()){
                    fake.Text=Delta("好")+"data: {\"usage\":"+counters+"}\n\n"+done;
                    try{Call(client,x=>cancel.Cancel(),cancel:cancel.Token,usage:save);Check(false,"late cancel");}
                    catch(OperationCanceledException){Check(seen==0,"no callback for timeout or cancellation");}
                }
            }
        }
        internal static void Run(){
            checks=0;Addresses();Usage();ConnectionFailures();
            var fake=new Fake();
            using(var client=new HttpClient(fake)){
                fake.Text="{\"choices\":[{\"message\":{\"reasoning_content\":\"private\",\"content\":\"你好🐾\"}}]}";
                Check(Call(client,delegate{throw new Exception();},false)=="你好🐾","nonstream JSON");
                Check(fake.Auth=="Bearer "+Secret&&fake.Url==Endpoint+"/v1/chat/completions"&&fake.Method=="POST"&&fake.ContentType=="application/json","per request headers");
                var posted=(IDictionary)new JavaScriptSerializer().DeserializeObject(fake.Body);
                var messages=(IList)posted["messages"];
                Check((string)posted["model"]=="model-name"&&!(bool)posted["stream"]&&messages.Count==Messages.Length&&!fake.Body.Contains(Secret),"body");
                for(int i=0;i<Messages.Length;i++){
                    var message=(IDictionary)messages[i];
                    Check((string)message["role"]==Messages[i].Key&&(string)message["content"]==Messages[i].Value,"context "+i);
                }
                fake.Text="{\"choices\":[{\"message\":{\"content\":[{\"type\":\"text\",\"text\":\"你好\"},{\"type\":\"reasoning\",\"text\":\"secret\"},{\"type\":\"output_text\",\"text\":\"！\"}]}}]}";
                Check(Call(client,key:"")=="你好！"&&fake.Auth==""&&fake.Body.Contains("\"stream\":true"),"segments and no sticky credentials");
                string wire="\uFEFF: comment\r\n\r\nevent: message\nid: 1\ndata: {\"choices\":\ndata: [{\"delta\":{\"role\":\"assistant\"}}]}\n\n"+
                    "data: {\"choices\":[{\"delta\":{\"reasoning_content\":\"private\"}}]}\n\n"+
                    Delta("我")+Delta("<thi")+Delta("nk>秘密")+"data: {\"choices\":[{\"delta\":{\"content\":\"</think>在\"}}]}\n\n"+
                    Delta("🐾")+Delta("<thinking>secret</thinking>")+Delta("<reasoning>private</reasoning>")+Delta("1 < 2")+
                    "data: {\"choices\":[],\"usage\":{}}\n\ndata: [DONE]\r\n\r\n";
                var progress=new List<string>();string expected="我在🐾1 < 2";
                fake.Input=new Fragments(Encoding.UTF8.GetBytes(wire)){Stall=true};
                Check(Call(client,progress.Add)==expected,"one-byte UTF8 SSE");
                Check(progress.Count>=2&&progress[0]=="我"&&progress[progress.Count-1]==expected,"cumulative streamed text");
                foreach(var value in progress)Check(expected.StartsWith(value,StringComparison.Ordinal),"reasoning filtered during stream");
                fake.Input=null;
                fake.Text="data: {\"choices\":[{\"delta\":{\"content\":\"ok\"},\"finish_reason\":\"stop\"}]}";
                Check(Call(client)=="ok","terminal finish without newline");
                fake.Text=Delta("incomplete");
                Rejected(()=>Call(client),"中断");
                fake.Text=Delta("ok").Replace("\r\n\r\n","\n")+"data: [DONE]";
                Check(Call(client)=="ok","adjacent records");
                foreach(int status in new[]{301,302,307,400,401,402,403,404,407,408,413,422,429,500,502,503,504}){
                    fake.Status=status;fake.Text=Secret;
                    int n=fake.Calls;Rejected(()=>Call(client),status.ToString());Check(fake.Calls==n+1,"no retry "+status);
                }
                fake.Status=200;fake.Throw=true;Rejected(()=>Call(client),"网络");fake.Throw=false;
                fake.Text="{\"error\":{\"message\":\""+Secret+"\"}}";Rejected(()=>Call(client),"服务返回错误");
                foreach(string text in new[]{"","  ","{\"choices\":[]}","{\"choices\":[{\"message\":{\"content\":null}}]}",
                    Delta("<think>secret</think>")+"data: [DONE]\n\n"}){
                    fake.Text=text;Rejected(()=>Call(client),"正文");
                }
                foreach(string text in new[]{"<html>"+Secret,"{","{}","data: broken\n\n","{\"choices\":[11]}"}){
                    fake.Text=text;Rejected(()=>Call(client),"格式");
                }
                fake.Input=new Fragments(new byte[]{0xEF,0xBF});Rejected(()=>Call(client),"格式");fake.Input=null;
                fake.Text=new string('A',2097153);Rejected(()=>Call(client),"过长");
                fake.Text=Delta(new string('A',65537))+"data: [DONE]\n\n";Rejected(()=>Call(client),"过长");
                int before=fake.Calls;
                Rejected(()=>Call(client,key:Secret+"\r\nfoo"),"密钥");
                Rejected(()=>Call(client,endpoint:"http://chat.example.invalid"),"HTTPS");
                Rejected(()=>Call(client,messages:new[]{new KeyValuePair<string,string>("user",new string('x',131073))}),"消息");
                using(var cts=new CancellationTokenSource()){
                    cts.Cancel();
                    try{Call(client,cancel:cts.Token);Check(false,"pre-cancel");}catch(OperationCanceledException){Check(true,"pre-cancel");}
                }
                Check(before==fake.Calls,"invalid requests never sent");
                fake.Input=new Fragments(Encoding.UTF8.GetBytes(Delta("等"))){Stall=true};
                using(var cts=new CancellationTokenSource()){
                    var watch=Stopwatch.StartNew();
                    try{Call(client,x=>cts.CancelAfter(40),cancel:cts.Token);Check(false,"cancel stalled read");}
                    catch(OperationCanceledException){Check(watch.ElapsedMilliseconds<2500,"cancel stalled read");}
                }
                fake.Input=new Fragments(new byte[0]){Stall=true};Rejected(()=>Call(client,timeout:60),"超时");
            }
            Console.WriteLine("LlmTransport: "+checks+" checks, local in-memory HTTP mock only");
        }
    }
}
