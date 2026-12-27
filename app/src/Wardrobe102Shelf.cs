using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Xiaobing
{
    public sealed partial class DawnState
    {
        // Keep the existing four numbered slots separate. The new lists hold
        // whole looks (theme + all five two-bit accessories), newest first.
        const int StarLimit=60,HistoryLimit=12;
        int[] stars102=new int[0],history102=new int[0];
        static int[] Looks102(int[] source,int count)
        {
            return (source??new int[0]).Where(Accessory108.Valid)
                .Distinct().Take(count).ToArray();
        }
        public int[] Favorites102 {get{return stars102;} set{stars102=Looks102(value,StarLimit);}}
        public int[] Recent102 {get{return history102;} set{history102=Looks102(value,HistoryLimit);}}
        internal void Worn102(int theme,int style,int wear=0)
        {
            if(theme<0 || theme>=Companion.Wardrobe8.Length || style<0 || style>1023)return;
            Recent102=new[]{Accessory108.Code(theme,style,wear)}.Concat(history102).ToArray();
        }
        internal bool Star102(int code)
        {
            if(!Accessory108.Valid(code))return false;
            if(stars102.Contains(code))stars102=stars102.Where(k=>k!=code).ToArray();
            else if(stars102.Length>=StarLimit)return false;
            else stars102=new[]{code}.Concat(stars102).ToArray();
            return true;
        }
    }
    internal sealed partial class Companion
    {
        internal void RecordLook102(int theme,int style,int wear=0)
        {
            if(Book.Bond.Paused)return;
            // When upgrading, remember the outfit we were already wearing.
            if(D8.Recent102.Length==0 && (D8.Theme!=0 || D8.Style!=0 || Book.Wear!=0))D8.Worn102(D8.Theme,D8.Style,Book.Wear);
            D8.Worn102(theme,style,wear);
        }
    }
    internal sealed partial class LinkWindow
    {
        bool OldWardrobe102 { get {return !trying && D.Theme==0 && D.Style==0 &&
            fox.Book.Seven.Suit!=0;} }
        int CurrentLook102 {get{return trying?Accessory108.Code(theme,style,pins108):Accessory108.Code(D.Theme,D.Style,fox.Book.Wear);}}
        bool ChangeStar102(int code)
        {
            if(!D.Star102(code)){hint.Text="已收藏 60 套搭配，先在「收藏与最近」移除一套吧。";return false;}
            fox.Save();
            hint.Text=fox.SaveProblem?"收藏变动暂未写入磁盘，请检查存档目录。":
                D.Favorites102.Contains(code)?"已收藏整套搭配，配饰也一起记下啦。":"已从收藏移除，穿搭保持不变。";
            return true;
        }
        Action StarButton102(double x,double y,double w,double h)
        {
            Action update=null;
            var star=Btn(Body,"",x,y,w,h,()=>{if(!OldWardrobe102 && ChangeStar102(CurrentLook102))update();},"#FAE6D0","#844119");
            star.Name="StarLook";
            update=()=>{
                bool marked=D.Favorites102.Contains(CurrentLook102);
                star.IsEnabled=!OldWardrobe102;
                star.Content=marked?"已收藏":"收藏搭配";
                star.ToolTip=OldWardrobe102?"试穿新衣橱的套装或配饰后即可收藏":marked?"点击取消收藏":"保存本套服装和所有配饰，试穿时也可以收藏";
                ToolTipService.SetShowOnDisabled(star,true);
            };
            update();return update;
        }
        void Shelf102(bool recent,int page)
        {
            StopPages();Body.Children.Clear();
            var codes=recent?D.Recent102:D.Favorites102;
            int count=Math.Max(1,(codes.Length+5)/6);
            page=Math.Max(0,Math.Min(count-1,page));
            Btn(Body,"我的收藏  "+D.Favorites102.Length,0,0,135,37,()=>Shelf102(false,0),recent?"#E4F0FB":navy,recent?navy:"#FFFFFF");
            Btn(Body,"最近穿过  "+D.Recent102.Length,144,0,135,37,()=>Shelf102(true,0),recent?navy:"#E4F0FB",recent?"#FFFFFF":navy);
            Btn(Body,"返回试衣间",577,0,117,37,()=>Page(4),"#D8F2EC",teal);
            if(codes.Length==0){
                Card(Body,0,50,694,276,"#EAF4FA");
                At(Body,Pic(75,4,150),272,67);
                var note=At(Body,Text(recent?"换上一套新衣，这里就会记住它。":"试到喜欢的搭配，点「收藏搭配」就能存到这里。",15,navy,true),0,233);
                note.Width=694;note.TextAlignment=TextAlignment.Center;
            }
            for(int j=0;j<6 && page*6+j<codes.Length;j++){
                int code=codes[page*6+j],suit=Accessory108.Theme(code),parts=Accessory108.Style(code),pins=fox.UnlockedPins108(Accessory108.Wear(code));
                int x=(j%3)*234,y=50+(j/3)*144;
                Card(Body,x,y,225,135,j%2==0?"#E3F0FB":"#E4F5F1");
                string name=suit==0 && (parts!=0 || pins!=0)?"轻装混搭":Companion.Wardrobe8[suit];
                var label=At(Body,Text(name,14,navy,true),x+12,y+8);label.Width=201;label.TextAlignment=TextAlignment.Center;
                var icon=At(Body,new Image{Source=art.ClassicLook(new Frame(0,0),suit,parts,pins),Width=93,Height=98},x+9,y+29);
                icon.ToolTip=name+"  ·  "+Parts102(parts,pins);
                Btn(Body,"试穿",x+109,y+39,102,36,()=>{
                    SelectLook(suit,parts,pins);Page(4);
                },navy,"#FFFFFF").Name="TryLook"+j;
                Btn(Body,D.Favorites102.Contains(code)?"取消收藏":"收藏搭配",x+109,y+84,102,35,()=>{
                    if(ChangeStar102(code)){string note=hint.Text;Shelf102(recent,page);hint.Text=note;}
                },"#FFFFFF").Name="StarShelf"+j;
            }
            if(count>1){
                Btn(Body,"上一页",205,342,101,35,()=>Shelf102(recent,page-1)).IsEnabled=page>0;
                var p=At(Body,Text((page+1)+" / "+count,14,navy,true),306,350);p.Width=82;p.TextAlignment=TextAlignment.Center;
                Btn(Body,"下一页",388,342,101,35,()=>Shelf102(recent,page+1)).IsEnabled=page+1<count;
            }
            hint.Text=recent?(fox.Book.Bond.Paused?"专属记忆已暂停。恢复后再记录最近穿过的搭配。":"记录试衣间最近穿过的 12 套不同搭配。只试穿不会改变记录。"):
                "最多收藏 60 套搭配。点击「试穿」返回试衣间查看细节，确认穿上后才会改变桌面造型。";
        }
        static readonly string[][] accessories102={
            new[]{"帽饰","水手帽","贝雷帽","毛帽","莓果结","星星帽","流星夹","樱花饰"},
            new[]{"颈饰","红围巾","领结","丝带"},
            new[]{"眼镜","茶色","海蓝","金边","圆框"},
            new[]{"背包","探险背包","探险内侧","探险外侧","焦糖小包","焦糖内侧","焦糖外侧"},
            new[]{"吊坠","雪花","铃铛","星光"}
        };
        static string Parts102(int style,int wear=0)
        {
            if(style==0 && wear==0)return "无额外配饰";
            return string.Join("，",Enumerable.Range(0,5).Select(j=>{
                int n=Accessory108.Index(j,style,wear);
                return n==0?"":accessories102[j][n];
            }).Where(s=>s.Length>0));
        }
    }
}
