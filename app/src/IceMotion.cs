using System;
using System.Text;
using System.Windows.Media;

namespace Xiaobing
{
    // This protocol describes an animation only. Neither the tag nor any
    // part of the answer is ever passed to a command, a tool, or a file API.
    internal static class IceMotion
    {
        internal const string Instruction =
            "如果适合用表情回应，可在回答最开头加一个动作标签，例如[动作:抱抱]，随后正常回答。"
            +"可选动作仅限安慰、抱抱、写代码、读书、晚安、小睡、庆祝、鼓掌、思考、回忆、开心、害羞、招手、比心、伸懒腰、喝水、送花。"
            +"尊重用户的拒绝和否定，不确定就省略标签。动作只是短暂表演，不会执行任务、改变设置或真的入睡。";

        sealed class Cue
        {
            internal readonly string name;
            internal readonly Move move;
            internal readonly string[] signals;
            internal Cue(string label,Move animation,string words) {
                name=label;move=animation;signals=words.Split('|');
            }
        }
        // Order is used only for local inference. All actions must be finite,
        // stationary clips; the actual sleep, wardrobe and reward paths are excluded.
        static readonly Cue[] cues={
            new Cue("抱抱",Move.Cuddle,"抱抱|抱一下|抱一抱|抱住|抱紧|拥抱我|抱我|拥抱|贴贴|给你一个抱|hugme|抱"),
            new Cue("庆祝",Move.Cheer,"庆祝|恭喜|祝贺|面试通过|面试过了|面试成功|通过了面试|通过面试|拿到offer|收到offer|拿到了offer|收到了offer|录取了|上岸了|考上了|成功了|成功啦|答辩通过|毕业快乐|生日快乐|congratulations"),
            new Cue("晚安",Move.Night,"晚安|睡觉了|去睡觉|该睡了|要睡了|早点睡|做个好梦|好梦|goodnight|睡觉"),
            new Cue("小睡",Move.Doze,"小睡|打盹|睡一会|午睡|眯一会|睡个午觉|困了|好困|打个盹"),
            new Cue("安慰",Move.Comfort,"安慰|好累|很累|有点累|累了|疲惫|辛苦了|难过|伤心|失落|心疼|压力好大|压力很大|委屈|焦虑|好烦|崩溃|想哭|失眠|孤单|孤独|沮丧"),
            new Cue("写代码",Move.Code,"写代码|敲代码|改代码|代码|编程|程序报错|调试|debug|写程序"),
            new Cue("读书",Move.Read,"读书|读论文|看论文|写论文|看书|阅读|复习|读文献|学习"),
            new Cue("回忆",Move.Album,"回忆|还记得|翻相册|看看相册|想起了|第一次见面"),
            new Cue("鼓掌",Move.Applaud,"鼓掌|拍手|拍爪"),
            new Cue("比心",Move.PlushHeart,"比心|爱你|喜欢你|想你了"),
            new Cue("害羞",Move.Shy,"害羞|脸红|可爱|夸我|不好意思啦"),
            new Cue("开心",Move.Wag,"开心|高兴|快乐|太棒了|太好了|好耶|哈哈|摇尾巴"),
            new Cue("伸懒腰",Move.Stretch,"伸懒腰|伸个懒腰|伸展|活动筋骨"),
            new Cue("喝水",Move.Water,"喝水|喝口水|补水"),
            new Cue("送花",Move.FlowerGift,"送花|送你一朵花|送我一朵花"),
            new Cue("招手",Move.Wave,"招手|挥手|挥挥手|挥爪|你好|早安|早上好|晚上好|打招呼|再见|拜拜|hello"),
            new Cue("思考",Move.Think,"思考|想一想|想想|想办法|分析|为什么|怎么办|如何|想不通|琢磨|想一下")
        };
        static Cue Find(string name) {
            foreach(var cue in cues)if(cue.name==name)return cue;
            return null;
        }
        static readonly char[] brackets={'[','【','［'};
        static readonly char[] close={']','】','］','\r','\n'};
        const string prefix="动作";
        static bool Space(char c){return c==' '||c=='\t'||c=='　'||c=='\ufeff';}
        // Parse the cumulative stream, never an isolated delta. Hold back a
        // possible partial tag, while preserving ordinary links and Markdown.
        static string Strip(string raw,bool partial,out string tag)
        {
            tag=null;
            if(string.IsNullOrEmpty(raw))return "";
            int start=0;
            while(start<raw.Length&&(Space(raw[start])||char.IsWhiteSpace(raw[start])))start++;
            int copied=0,at=0;
            StringBuilder result=null;
            while((at=raw.IndexOfAny(brackets,at))>=0){
                int i=at+1;
                while(i<raw.Length && Space(raw[i]))i++;
                int seen=0;
                while(seen<prefix.Length && i<raw.Length && raw[i]==prefix[seen]){i++;seen++;}
                if(seen==prefix.Length)while(i<raw.Length && Space(raw[i]))i++;
                if(i==raw.Length && partial){
                    if(result==null)result=new StringBuilder();
                    result.Append(raw,copied,at-copied);
                    return at==start?"":result.ToString();
                }
                if(seen!=prefix.Length || i==raw.Length || (raw[i]!=':' && raw[i]!='：')){at++;continue;}
                int end=raw.IndexOfAny(close,i+1);
                bool ok=end>i && raw[end]!='\r' && raw[end]!='\n';
                if(result==null)result=new StringBuilder();
                if(at>start)result.Append(raw,copied,at-copied);
                // Only one exact leading directive can animate. Strip misplaced,
                // duplicate and unsupported directives without interpreting them.
                tag=tag==null && at==start && ok && end-i<=16
                    ?raw.Substring(i+1,end-i-1).Trim():"";
                copied=at=(end<0?raw.Length:ok?end+1:end);
                if(result.Length==0){
                    while(at<raw.Length && char.IsWhiteSpace(raw[at]))at++;
                    copied=at;
                }
            }
            return result==null?raw:result.Append(raw,copied,raw.Length-copied).ToString();
        }
        internal static string Clean(string raw,bool partial){
            string ignored;return Strip(raw,partial,out ignored);
        }

        static readonly string[] negatives={
            "不","别","没","未","无意","拒绝","没有","并未","还没","不太","不想","不想要",
            "不需要","别再","不要","不要再","不要给我","不要跟我","别给我","不能","不许","不准",
            "不用","不用再","不必","不愿","不会","别说","不要说","不是","并没有","不打算",
            "不喜欢","避免","不可以","不再","不要去","不想再","不想去","不想被","不要让我","别让小冰",
            "不要帮我","不要给","别给","不要替我","别替我","别跟我","别再给我","不要再给我","无需","不希望你","别再对我",
            "不要对我","不想让你","别对我","不用给我","请勿","不准你","不让你","don’t","don't","donot"
        };
        static readonly string[] badNews={
            "面试没过","面试没通过","面试没有过","面试没有通过","面试未通过","面试未过","面试挂了",
            "面试失败","面试没成功","面试被拒","面试被刷","没拿到offer","没有拿到offer","没收到offer","没有收到offer",
            "被拒了","落选","没考上","没成功","没有成功","失败了","没录取","被淘汰","没上岸","没通过面试",
            "不开心","不高兴","不快乐","不太开心","不太高兴","心情不好","睡不着"
        };
        static readonly string[] stop={
            "不要动","别动","不许动","不用动","停止动作","别做动作","别表演","不需要动作","不要表演",
            "不用表演","不要做动作","不想看动作","别打扰","不要打扰","安静一点","只回答","只用文字",
            "不要有动作","不做动作","不要任何动作","不要联动","不用联动","关闭动作","禁用动作","不要做任何动作",
            "保持不动","原地不动","别做任何动作","不要做出任何动作","不准动","不用做动作","不要动画","不想看动画"
        };
        static bool ContainsAny(string s,string[] words){
            foreach(var word in words)if(s.IndexOf(word,StringComparison.Ordinal)>=0)return true;
            return false;
        }
        static bool NegativeAt(string text,int index){
            foreach(var token in negatives)
                if(index>=token.Length && string.CompareOrdinal(text,index-token.Length,token,0,token.Length)==0)return true;
            return false;
        }
        // A rejected gesture also blocks the same suggestion in the reply.
        static int Match(string text,Cue cue) {
            int state=0,last=-1,first=-1;
            foreach(string word in cue.signals){
                int k=0;
                while((k=text.IndexOf(word,k,StringComparison.Ordinal))>=0){
                    int end=k+word.Length;
                    bool negative=NegativeAt(text,k);
                    // Smaller fragments like “抱” inside “别抱抱” must not undo
                    // an earlier negation. A standalone verb is a veto only.
                    if((negative || word.Length>1) && (end>last || (end==last && k<first))){
                        state=negative?-1:1;last=end;first=k;
                    }
                    k=end;
                }
            }
            return state;
        }
        static string Normal(string value){
            return (value??"").Replace(" ","").Replace("　","").ToLowerInvariant();
        }
        static bool Blocked(string text,Cue cue){
            if(Match(text,cue)<0)return true;
            if(cue.name=="晚安" || cue.name=="小睡")
                return text.Contains("不想睡") || text.Contains("不要睡") || text.Contains("别睡") ||
                    text.Contains("不要打盹") || text.Contains("不困") || text.Contains("睡不着");
            return false;
        }
        internal static string Choose(string question,string raw)
        {
            string tag;
            string text=Strip(raw,false,out tag);
            if(string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(question))return "";
            string q=Normal(question),a=Normal(text);
            if(ContainsAny(q,stop))return "";
            Cue explicitCue=tag==null?null:Find(tag);
            if(tag!=null && explicitCue==null)return "";
            bool disappointed=ContainsAny(q,badNews);
            if(disappointed && (explicitCue==null || explicitCue.name=="庆祝" ||
                explicitCue.name=="开心" || explicitCue.name=="鼓掌")){
                if(Match(q,Find("抱抱"))>0 && Match(a,Find("抱抱"))>=0)return "抱抱";
                return Match(q,Find("安慰"))<0 || Match(a,Find("安慰"))<0?"":"安慰";
            }
            if(explicitCue!=null)
                return Blocked(q,explicitCue) || Blocked(a,explicitCue)?"":explicitCue.name;
            foreach(var cue in cues)
                if(Match(q,cue)>0 && !Blocked(q,cue) && !Blocked(a,cue))return cue.name;
            foreach(var cue in cues)
                if(Match(a,cue)>0 && !Blocked(a,cue) && !Blocked(q,cue))return cue.name;
            return "";
        }
        internal static string Play(Desktop host,string question,string raw){
            if(host==null || !host.Dispatcher.CheckAccess())return "";
            var cue=Find(Choose(question,raw));
            return cue!=null && host.StartIceMotion(cue.name)?cue.name:"";
        }
        internal static Move ClipFor(string name){
            var cue=Find(name);return cue==null?Move.Idle:cue.move;
        }
        internal static ImageSource Portrait(Sprites art,string action,long elapsedMs)
        {
            if(art==null)return null;
            Move move=ClipFor(action);
            if(move==Move.Idle || elapsedMs>=Animation.Get(move).Duration)return art[new Frame(0,0)];
            return art.Preview106(Motion106.Sample(move,Math.Max(0,elapsedMs),0),0,0,0);
        }
    }
}
