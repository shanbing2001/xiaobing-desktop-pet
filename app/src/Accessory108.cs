using System;
using System.Collections.Generic;
using System.Linq;

namespace Xiaobing
{
    // Preserve all previous theme*1024+style numbers. A tagged value adds
    // the original eight pins, including the two separately drawn bags.
    internal static class Accessory108
    {
        const int Tagged=1<<24;
        internal static int Code(int theme,int style,int wear){
            int id=theme*1024+style;
            return wear==0?id:Tagged | ((wear&255)<<15) | id;
        }
        internal static int Theme(int id){return (id>>10)&31;}
        internal static int Style(int id){return id&1023;}
        internal static int Wear(int id){return (id>>15)&255;}
        internal static bool Valid(int id){
            if(id<0 || Theme(id)>=Companion.Wardrobe8.Length)return false;
            int bits=Wear(id),head=bits&99;
            return (head&(head-1))==0 && (bits&144)!=144 && id==Code(Theme(id),Style(id),bits);
        }
        internal static int Mask(int slot){return slot==0?99:slot==1?8:slot==2?4:slot==3?144:0;}
        internal static int Slot(int pin){return pin==2?2:pin==3?1:pin==4 || pin==7?3:0;}
        internal static int Clear(int style,int slot){return style&~(3<<(2*slot));}
        internal static int Clean(int style,int wear){
            if((wear&99)!=0)style&=~3;
            if((wear&8)!=0)style&=~12;
            if((wear&4)!=0)style&=~48;
            return style;
        }
        internal static int Index(int slot,int style,int wear){
            int s=(style>>(2*slot))&3;
            switch(slot){
                case 0:return (wear&1)!=0?4:(wear&2)!=0?5:(wear&32)!=0?6:(wear&64)!=0?7:s;
                case 1:return (wear&8)!=0?1:s;
                case 2:return (wear&4)!=0?4:s;
                case 3:return (wear&16)!=0?3+Math.Max(1,s):(wear&128)!=0?Math.Max(1,s):s;
                default:return s;
            }
        }
        internal static void Select(int slot,int choice,ref int style,ref int wear){
            bool expedition=slot==3 && (wear&128)!=0;
            style=Clear(style,slot);wear&=~Mask(slot);
            if(slot==0 && choice>=4){wear|=new[]{1,2,32,64}[choice-4];return;}
            if(slot==2 && choice==4){wear|=4;return;}
            if(slot==3 && choice>0){
                if(choice>3){wear|=16;choice-=3;}
                else if(expedition)wear|=128;
                if((wear&144)!=0 && choice==1)return;
            }
            style|=choice<<(2*slot);
        }
    }
    internal sealed partial class Companion
    {
        internal int UnlockedPins108(int mask){
            if(Book.Points<Diary.Gates[2])mask&=~64;
            if(Book.Points<Diary.Gates[3])mask&=~128;
            return mask&255;
        }
        internal void Toggle108(int pin){
            if(pin<0 || pin>=Sprites.ClothesNames.Length)return;
            int bit=1<<pin;
            int wear=Book.Wear,slot=Accessory108.Slot(pin),style=D8.Style;
            // The standard red scarf and expedition pack also have a
            // direct selector in the fitting room. Pressing again removes it.
            bool same=(wear&Accessory108.Mask(slot))==0 &&
                ((pin==3 && (style&12)==4) || (pin==7 && (style&192)!=0));
            if(!same && (wear&bit)==0 && UnlockedPins108(bit)==0)return;
            int next=same?wear:Sprites.ToggleItem(wear,pin);
            if(slot!=3 || (next&144)==0)style=Accessory108.Clear(style,slot);
            Mix108(D8.Theme,style,next);
        }
        internal void Mix108(int theme,int style,int wear){
            if(theme<0 || theme>=Wardrobe8.Length || style<0 || style>1023)return;
            wear=UnlockedPins108(wear);
            style=Accessory108.Clean(style,wear);
            if(!Accessory108.Valid(Accessory108.Code(theme,style,wear)))return;
            if(D8.Theme==theme && D8.Style==style && Book.Seven.Suit==0 && Book.Wear==wear)return;
            if(wear==0){Outfit8(theme,style);return;}
            RecordLook102(theme,style,wear);
            bool change=theme!=D8.Theme;
            D8.Theme=theme; D8.Style=style;
            Book.Wear=wear;Book.Seven.Suit=0;Book.Page.Outfits++;
            if(change && theme>0)Wear95(theme);
            Book.Page.Portrait(new Frame(0,0),wear,false,false,false,this);
            Save();
        }
    }
}
