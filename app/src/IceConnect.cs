using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Xiaobing {
    internal sealed partial class LinkWindow {
        sealed partial class IceChat {
            static readonly string[] names={"DeepSeek","OpenAI","通义千问 · 北京","Ollama · 本机","自定义接口"};
            static readonly string[] addresses={
                "https://api.deepseek.com/chat/completions","https://api.openai.com/v1/chat/completions",
                "https://{WorkspaceId}.cn-beijing.maas.aliyuncs.com/compatible-mode/v1/chat/completions",
                "http://127.0.0.1:11434/v1/chat/completions",""};
            static readonly string[] models={"deepseek-flash","gpt-5-mini","qwen-plus","qwen3:8b",""};
            ComboBox provider;
            TextBox endpoint,model;
            CheckBox streaming,remember,reportUsage;
            PasswordBox secret;
            Button probeBtn;
            bool loading,remembered;
            TextBox Field(string id,int x,int y,int w,int limit,string title){
                var box=At(form,new TextBox{Name=id,Width=w,Height=34,Padding=new Thickness(8,3,6,3),
                    BorderBrush=Ink("#B3CDE5"),VerticalContentAlignment=VerticalAlignment.Center,FontSize=13,
                    IsUndoEnabled=false,MaxLength=limit,ToolTip=title},x,y);
                System.Windows.Automation.AutomationProperties.SetName(box,title);return box;
            }
            static int MatchPreset(string url){
                for(int i=0;i<addresses.Length-1;i++)if(addresses[i]==url)return i;
                return addresses.Length-1;
            }
            void BuildSettings(){
                At(form,Text("AI 连接设置",19,navy,true),3,4);
                At(form,Text("兼容 Chat Completions",12,sub),140,12);
                ActionBtn(form,"返回聊天","ConnectBack",584,0,110,36,()=>Back(false));
                Card(form,0,47,694,230,"#EDF5FC");
                At(form,Text("服务商",13,navy,true),16,60);
                At(form,Text("模型名称",13,navy,true),286,60);
                provider=At(form,new ComboBox{Name="Provider",Width=255,Height=34,ItemsSource=names,
                    Padding=new Thickness(8,4,3,4),VerticalContentAlignment=VerticalAlignment.Center},16,82);
                model=Field("Model",286,82,392,256,"可替换为账户可用的模型名称");
                At(form,Text("接口地址",13,navy,true),16,124);
                At(form,Text("支持完整地址或 /v1 基地址，本机服务可用 HTTP",12,sub),99,125);
                endpoint=Field("Endpoint",16,146,662,2048,"只向此地址发送消息。更换地址会清空已填密钥");
                At(form,Text("API 密钥",13,navy,true),16,190);
                At(form,Text("本机 Ollama 可留空",12,sub),99,191);
                secret=At(form,new PasswordBox{Name="ApiKey",Width=375,Height=34,Padding=new Thickness(8,3,6,3),
                    VerticalContentAlignment=VerticalAlignment.Center,MaxLength=4096,BorderBrush=Ink("#B3CDE5")},16,212);
                System.Windows.Automation.AutomationProperties.SetName(secret,"API 密钥");
                remember=At(form,new CheckBox{Name="Remember",Content="为当前 Windows 用户加密记住密钥",FontSize=13},404,221);
                remember.ToolTip="仅点「保存并使用」时生效。取消勾选后再保存可移除已保存的密钥。";
                streaming=At(form,new CheckBox{Name="Stream",Content="流式回复",FontSize=13},5,295);
                reportUsage=At(form,new CheckBox{Name="ReportUsage",Content="请求流式用量",FontSize=13,ToolTip="兼容服务可返回 Token 统计。若接口拒绝此参数，可取消勾选再试。"},111,295);
                At(form,Text("连接测试可能收费。「本次使用」在退出小冰后失效。",12,sub),263,295);
                ActionBtn(form,"清除配置","Forget",0,338,112,43,Forget,"#FCECEF","#A34250");
                probeBtn=ActionBtn(form,"测试连接","Probe",124,338,122,43,()=>{if(Busy)Cancel();else Send(true);});
                ActionBtn(form,"本次使用","Use",408,338,127,43,()=>Apply(false),"#D6F0EF",teal);
                ActionBtn(form,"保存并使用","Save",546,338,148,43,()=>Apply(true),navy,"#FFFFFF");
                provider.SelectionChanged+=delegate{
                    if(loading||provider.SelectedIndex<0)return;
                    int i=provider.SelectedIndex;
                    loading=true;
                    endpoint.Text=addresses[i];model.Text=models[i];secret.Clear();remember.IsChecked=false;loading=false;
                    reportUsage.IsChecked=IceProfiles.SupportsStats(endpoint.Text);
                    if(i==2)Note("将 {WorkspaceId} 替换成你的百炼业务空间 ID，或粘贴控制台提供的完整接口。");
                    else if(i==3)Note("请先在本机运行 Ollama，把模型名称改成已下载的模型。");
                    else if(i==4)Note("填写兼容的 HTTPS 地址或本机地址。请核对服务商，再输入密钥。");
                    else Note("请使用对应服务商提供的密钥和已开通的模型。更换接口不会沿用旧密钥。");
                };
                endpoint.TextChanged+=delegate{
                    if(loading)return;
                    bool has=secret.Password.Length>0;
                    secret.Clear();remember.IsChecked=false;
                    reportUsage.IsChecked=IceProfiles.SupportsStats(endpoint.Text);
                    loading=true;provider.SelectedIndex=MatchPreset(endpoint.Text.Trim());loading=false;
                    if(has)Note("接口地址已修改，原有密钥已从输入框移除。请确认地址后重新填写。");
                };
            }
            void Settings(){
                if(Busy||configuring)return;
                configuring=true;loading=true;
                main.Visibility=Visibility.Collapsed;form.Visibility=Visibility.Visible;
                provider.SelectedIndex=config==null?0:MatchPreset(config.Endpoint);
                model.Text=config==null?models[0]:config.Model;
                endpoint.Text=config==null?addresses[0]:config.Endpoint;
                streaming.IsChecked=config==null||config.Stream;
                reportUsage.IsChecked=config==null?IceProfiles.SupportsStats(endpoint.Text):session.Active.Usage;
                secret.Password=config==null?"":config.Key;
                remember.IsChecked=remembered&&secret.Password.Length>0;
                loading=false;
                if(initialError!=null)Note(initialError,true);
                else Note("请先核对接口地址。保存的设置位于安装目录下的「本机设置」，不随存档迁移。");
            }
            void Back(bool selectAI){
                if(Busy)return;
                secret.Clear();form.Visibility=Visibility.Collapsed;main.Visibility=Visibility.Visible;
                configuring=false;
                Switch(selectAI||(online&&config!=null&&ValidKey(config)));
            }
            LlmSettings ReadForm(){
                string url=LlmTransport.Normalize(endpoint.Text);
                if(endpoint.Text.IndexOfAny(new[]{'{','}'})>=0){
                    Note("请把地址中的 {WorkspaceId} 替换为实际业务空间 ID。",true);return null;
                }
                if(url==null){Note("请输入 HTTPS 接口地址，或使用本机 HTTP。网址中请勿附加密钥、参数或片段。",true);return null;}
                string m=model.Text.Trim();
                if(m.Length==0){Note("请填写模型名称。",true);return null;}
                string key=secret.Password.Trim();
                if(key.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase))key=key.Substring(7).Trim();
                foreach(char c in key)if(char.IsControl(c)||char.IsWhiteSpace(c)||c>126){Note("密钥包含空格或特殊字符，请重新复制。",true);return null;}
                return new LlmSettings{Endpoint=url,Model=m,Key=key,Stream=streaming.IsChecked==true};
            }
            bool ValidKey(LlmSettings s){
                string address=LlmTransport.Normalize(s.Endpoint);
                if(address==null||string.IsNullOrWhiteSpace(s.Model)){Note("请先检查连接设置。",true);return false;}
                var host=new Uri(address).Host;
                if(string.IsNullOrEmpty(s.Key)&&(host=="api.deepseek.com"||host=="api.openai.com"||host.EndsWith(".maas.aliyuncs.com",StringComparison.OrdinalIgnoreCase))){
                    Note("此服务需要 API 密钥，请在「连接设置」中填写。",true);return false;
                }
                return true;
            }
            void Apply(bool save){
                if(Busy)return;
                var s=ReadForm();if(s==null)return;
                bool keep=save&&remember.IsChecked==true&&!string.IsNullOrWhiteSpace(s.Key);
                if(!ValidKey(s))return;
                try{session.Apply(s,save,keep,reportUsage.IsChecked==true);if(save)initialError=null;}
                catch(InvalidOperationException e){Note(e.Message,true);return;}
                catch(Exception){Note("无法保存。请检查原有设置，或选择「本次使用」。",true);return;}
                SetCurrent();
                Back(true);
                if(save&&session.Warning!=null){initialError=session.Warning;Note(session.Warning,true);return;}
                Note(save?(keep?"已加密保存连接和密钥。只在你主动发送时请求模型。":s.Key.Length>0?"已保存连接。密钥仅本次使用，下次需重新填写。":"已保存连接，未保存密钥。"):"本次使用的连接保留至退出小冰，不改变已保存的配置。");
            }
            bool ConfirmTest(LlmSettings s){
#if VERIFY
                return TestConfirm;
#else
                return MessageBox.Show(window,"将向以下接口发送一条「请只回复 OK」的测试消息，服务商可能收费。不会附带聊天记录。\n\n"+
                    s.Endpoint+"\n模型  "+s.Model+"\n\n现在测试吗？","测试 AI 连接",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;
#endif
            }
            void Forget(){
                if(Busy)return;
#if !VERIFY
                if(MessageBox.Show(window,"清除所有模型的连接、密钥和本次 AI 聊天记录吗？记忆簿、本地聊天和养成进度会保留。",
                    "清除 AI 设置",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
#endif
                try{session.ResetAI();}
                catch(InvalidOperationException e){Note(e.Message,true);return;}
                catch(Exception){Note("未能清除已保存的连接。请确认设置文件可写。",true);return;}
                initialError=null;config=null;remembered=false;secret.Clear();
                if(online){online=false;Restore();}
                Back(false);Note("所有模型配置和 AI 聊天已清除。记忆簿保留。");
            }
        }
    }
}
