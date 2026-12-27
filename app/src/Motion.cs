using System;

namespace Xiaobing
{
    internal enum Move { Idle, Wave, Jump, Ask, Think, Rub, Berry, Sleep, Wake, Left, Right, Peek,
                         Stretch, Shy, HugTail, Present, Love, Sneak, Yawn,
                         Milk, Fish, Cream, Belly, Tail, Carry, Land, EarLeft, EarRight, Cheek,
                         Groom, Scratch, Sneeze, Tongue, GazeAway, Nuzzle,
                         Spring, Summer, Autumn, Winter, Wish,
                         Code, Read, NightLight, Cake, Cheer, Fireworks, Invite, Pounce, Cover, Comfort, Embrace, Wag, Slow, Pajamas, StarForm, Water, Full, Camera, Letter, Album, Sniff, Paw, Quilt, Teddy, HideBox, Can, Watch, Cozy, BrushFur, Parcel, Drowsy, PeekTail, Lantern, Rice, Beg, Startle, Munch, Bake, Aqua, Doze, Plush, Flutter, Costume, Dizzy,
                         Chin,Squeeze,Hold,Fetch,Share,FlowerGift,Climb,Peep,Applaud,Postcard,Cuddle,Scarf,Wiggle,Rise,Lap,Bundle, Expect, Lean, Itch, BackRub, Kicks, Offer, Stride, Pivot, Mimic, Fake, Stash, Clean, Glass, Draw, Wind, Night, PlushHeart, Brake, Dress }

    // Rows 0-10 are the original pet poses. The remaining rows are the new art.
    internal struct Frame
    {
        internal readonly int Row, Column;
        internal Frame(int row, int column) { Row = row; Column = column; }
        internal static Frame Look(int sector) { return new Frame(9 + sector / 8, sector % 8); }
        public override string ToString() { return Row + "/" + Column; }
    }

    internal sealed class Clip
    {
        internal readonly int Row;
        internal readonly int[] Columns;
        internal readonly int[] Ends;
        internal readonly int Duration;
        internal Clip(int row, params int[] steps)
        {
            Row = row;
            Columns = new int[steps.Length / 2];
            Ends = new int[Columns.Length];
            for (int i = 0; i < Columns.Length; i++)
            {
                Columns[i] = steps[2 * i];
                Duration += steps[2 * i + 1];
                Ends[i] = Duration;
            }
        }
        internal Frame At(long elapsed)
        {
            elapsed = Math.Max(0, elapsed) % Duration;
            int i = 0;
            while (i + 1 < Columns.Length && elapsed >= Ends[i]) i++;
            return new Frame(Row, Columns[i]);
        }
    }

    internal static class Animation
    {
        internal static readonly Clip Idle = new Clip(0, 0,1580, 1,1740, 2,85, 3,105, 4,85, 5,1020);
        static readonly Clip Wave = new Clip(3, 0,140, 1,170, 2,225, 1,145, 2,265, 3,200);
        static readonly Clip Jump = new Clip(4, 0,135, 1,100, 2,165, 3,100, 4,145);
        static readonly Clip Ask = new Clip(6, 0,140, 1,160, 2,260, 3,270, 2,190, 3,310, 4,205, 5,150);
        static readonly Clip Think = new Clip(7, 0,155, 1,240, 2,290, 3,290, 4,335, 5,175);
        static readonly Clip Peek = new Clip(8, 0,160, 1,220, 2,250, 3,320, 4,390, 5,180);
        static readonly Clip Rub = new Clip(11, 0,95, 1,140, 2,240, 3,270, 4,250, 5,325);
        static readonly Clip Berry = new Clip(12, 0,310, 1,280, 2,325, 3,385, 4,330, 5,410);
        internal static readonly Clip Settle = new Clip(13, 0,320, 1,460, 2,320, 3,340);
        static readonly Clip Nap = new Clip(13, 3,1020, 4,850, 3,1050, 4,420, 5,175, 4,290);
        static readonly Clip Wake = new Clip(13, 3,130, 2,140, 1,260, 0,175);
        static readonly Clip Right = new Clip(1, 0,85, 1,85, 2,85, 3,85, 4,85, 5,85, 6,85, 7,85);
        static readonly Clip Left = new Clip(2, 0,85, 1,85, 2,85, 3,85, 4,85, 5,85, 6,85, 7,85);
        static readonly Clip Stretch = new Clip(14, 0,320, 1,260, 2,280, 3,595, 2,210, 4,255, 5,450);
        static readonly Clip Shy = new Clip(15, 0,125, 1,185, 2,240, 3,450, 4,540, 3,200, 2,260, 5,430);
        static readonly Clip Sneak = new Clip(15, 1,180, 3,240, 4,630, 3,230, 4,480, 1,185, 0,130);
        static readonly Clip HugTail = new Clip(16, 0,330, 1,290, 2,390, 3,360, 4,440, 5,850);
        static readonly Clip Present = new Clip(17, 0,240, 1,340, 2,330, 3,610, 4,535, 5,810);
        static readonly Clip Love = new Clip(18, 0,180, 1,245, 2,300, 3,400, 4,650, 5,615);
        static readonly Clip Yawn = new Clip(13, 0,335, 1,610, 2,320, 0,310);
        static readonly Clip Milk = new Clip(19, 0,300, 1,270, 2,490, 1,130, 3,340, 4,390, 5,520);
        static readonly Clip Fish = new Clip(20, 0,320, 1,285, 2,360, 3,385, 4,290, 5,405);
        static readonly Clip Cream = new Clip(21, 0,365, 1,280, 2,390, 3,340, 4,470, 5,425);
        static readonly Clip Belly = new Clip(22, 0,105, 1,155, 2,155, 3,255, 4,245, 5,290, 4,275, 5,340, 3,230, 2,160, 1,145, 0,100);
        static readonly Clip Tail = new Clip(23, 0,100, 1,245, 2,230, 3,360, 2,155, 3,220, 4,540, 5,410, 0,100);
        static readonly Clip Carry = new Clip(24, 0,130, 1,140, 2,115, 3,140, 4,140, 5,125);
        static readonly Clip Land = new Clip(4, 3,120, 4,220);
        static readonly Clip EarLeft = new Clip(25, 0,115, 4,145, 0,135, 4,265, 2,165);
        static readonly Clip EarRight = new Clip(25, 1,115, 5,145, 1,135, 5,265, 2,165);
        static readonly Clip Cheek = new Clip(15, 0,100, 1,170, 2,470, 5,340, 2,350, 0,110);
        static readonly Clip Groom = new Clip(26, 0,230, 1,285, 0,195, 1,305, 0,230);
        static readonly Clip Scratch = new Clip(26, 3,210, 2,155, 3,160, 2,155, 3,160, 2,155, 3,300);
        static readonly Clip Sneeze = new Clip(26, 4,510, 5,180, 4,160, 5,270);
        static readonly Clip Tongue = new Clip(12, 5,140, 4,510, 5,310);
        static readonly Clip GazeAway = new Clip(25, 2,860, 0,440, 1,510, 2,350);
        static readonly Clip Nuzzle = new Clip(11, 0,95, 1,135, 2,240, 3,290, 4,285, 5,295);
        static readonly Clip Blossom = new Clip(27, 0,280, 1,370, 2,390, 3,480, 4,560, 5,705);
        static readonly Clip Melon = new Clip(28, 0,350, 1,360, 2,415, 3,370, 4,480, 5,645);
        static readonly Clip Maple = new Clip(29, 0,345, 1,410, 2,365, 3,345, 4,510, 5,665);
        static readonly Clip Snowman = new Clip(30, 0,345, 1,435, 2,415, 3,445, 4,510, 5,860);
        static readonly Clip Stardust = new Clip(31, 0,325, 1,340, 2,400, 3,480, 4,640, 5,750);

        static readonly Clip FxCode=new Clip(32,0,500,1,220,2,250,3,270,1,215,2,190,3,310,4,340,1,235,2,250,3,300,5,600);
        static readonly Clip FxRead=new Clip(33,0,720,1,640,2,340,3,400,4,460,3,270,4,580,5,775);
        static readonly Clip FxNightLight=new Clip(34,0,520,1,420,2,730,1,360,3,440,4,530,5,1150);
        static readonly Clip FxCake=new Clip(35,0,580,1,530,2,770,1,360,2,1240);
        static readonly Clip FxCheer=new Clip(35,3,380,4,295,5,515,4,345,5,485,4,620);
        static readonly Clip FxFireworks=new Clip(35,3,505,4,540,5,760,4,550,5,720,4,740,5,660,4,640);
        static readonly Clip FxInvite=new Clip(36,0,530,1,580,0,380,1,440,2,1180);
        static readonly Clip FxPounce=new Clip(36,3,355,4,175,3,150,4,170,3,160,4,100,5,395,3,320);
        static readonly Clip FxCover=new Clip(37,0,360,1,690,2,540,1,380,2,590);
        static readonly Clip FxComfort=new Clip(37,3,630,4,470,5,1190);
        static readonly Clip FxEmbrace=new Clip(37,3,430,4,540,5,990,4,300,5,990);
        static readonly Clip FxWag=new Clip(38,0,155,1,175,2,145,3,245,4,155,5,180,1,130,2,160,3,275,4,180,5,250);
        static readonly Clip FxSlow=new Clip(38,0,820,1,700,2,625,4,585,5,830);
        static readonly Clip FxPajamas=new Clip(39,0,630,1,810,2,1850);
        static readonly Clip FxStarForm=new Clip(39,3,570,4,770,5,1250,4,820,5,815);
        static readonly Clip FxWater=new Clip(40,0,570,1,700,2,850,0,610);
        static readonly Clip FxFull=new Clip(40,3,610,4,545,5,850,4,400,5,990);
        static readonly Clip FxCamera=new Clip(41,0,890,1,540,0,570,1,1320);
        static readonly Clip FxLetter=new Clip(41,2,950,3,1190,2,630,3,810);
        static readonly Clip FxAlbum=new Clip(41,4,1170,5,1270,4,940);
        static readonly Clip FxSniff=new Clip(42,0,250,1,300,0,180,1,245,2,450);
        static readonly Clip FxPaw=new Clip(42,3,280,4,340,5,240,4,235,5,470);
        static readonly Clip FxQuilt=new Clip(43,0,530,1,510,2,590,3,680,4,810,5,1270,4,1200,5,1300);
        static readonly Clip FxTeddy=new Clip(44,0,310,1,390,2,710,3,590,4,800,3,430,4,620,5,1390);
        static readonly Clip FxHideBox=new Clip(45,0,580,1,415,2,1250,3,735,4,630,2,530,3,270,4,215,5,960,0,450);
        static readonly Clip FxCan=new Clip(46,0,520,1,420,2,530,3,620,4,745,3,415,5,990);
        static readonly Clip FxWatch=new Clip(47,0,585,1,850,2,630,3,1390,2,615,1,670,4,735,5,1270);
        static readonly Clip FxCozy=new Clip(48,0,550,1,520,2,765,1,650,2,510,3,580,4,910,5,1540);
        static readonly Clip[] DayClips={
            new Clip(49,0,470,1,360,2,470,3,480,2,510,3,440,4,440,5,970),
            new Clip(50,0,570,1,660,2,525,3,625,4,720,5,1170),
            new Clip(51,0,630,1,540,2,670,1,420,2,560,3,740,4,860,5,1210),
            new Clip(52,0,380,1,260,2,360,3,810,4,680,3,540,4,720,5,840),
            new Clip(53,0,600,1,540,2,780,3,630,4,1020,5,1450),
            new Clip(54,0,460,1,490,2,390,3,520,2,470,3,420,4,540,5,1020)
        };
        static readonly Clip[] SoulClips={
            new Clip(55,0,200,1,330,2,420,3,670,4,530,3,525,5,780),
            new Clip(56,0,110,1,185,2,200,3,450,4,530,3,220,4,390,5,630),
            new Clip(57,0,210,1,275,2,320,3,655,4,320,5,625),
            new Clip(58,0,500,1,440,2,420,1,380,2,420,1,400,3,740,4,655,5,1160),
            new Clip(59,0,840,1,750,2,810,3,940,4,1130,3,520,5,1120),
            new Clip(60,0,470,1,720,2,825,3,890,4,1010,5,1340),
            new Clip(61,0,610,1,690,2,840,3,800,4,1220,5,1500),
            new Clip(62,0,1020,1,780,2,910,3,160,4,150,5,1180),
            new Clip(63,0,970,1,970,2,970,3,970,4,970,5,970),
            new Clip(64,0,145,1,165,2,150,3,350,4,680,5,610)
        };
        static readonly Clip[] ResonanceClips={
            new Clip(65,0,105,1,135,2,175,3,240,4,340,5,490,4,250,3,175,2,145,1,110,0,130),
            new Clip(66,0,85,1,100,2,145,3,190,4,240,5,385,4,194,3,170,2,118,1,100,0,130),
            new Clip(67,0,115,1,146,2,161,3,266,4,340,5,428,4,252,3,189,2,140,1,124,0,145),
            new Clip(68,0,208,1,234,2,142,4,78,3,155,4,72,2,155,4,73,3,168,4,262,5,852),
            new Clip(69,0,186,1,172,2,198,3,255,4,292,5,850,4,345,5,552),
            new Clip(70,0,175,1,175,2,205,3,242,4,311,5,890,4,290,5,552),
            new Clip(71,0,145,1,125,2,146,3,170,4,136,5,127,4,117,3,137,2,126,1,131),
            new Clip(72,0,165,1,130,2,123,3,164,4,236,5,548,4,267,3,188,2,163,1,135,0,200),
            new Clip(73,0,100,1,105,2,126,3,118,4,93,5,155,4,101,3,139,4,100,5,193,4,124,3,137,2,142,1,152,0,125),
            new Clip(74,0,180,1,180,2,230,3,272,4,385,5,876,4,285,3,320,2,181,1,154,0,146),
            new Clip(75,0,124,1,138,2,160,3,245,4,312,5,510,4,318,5,413,4,188,3,148,2,114,1,110,0,130),
            new Clip(76,0,152,1,165,2,235,3,280,4,195,5,450),
            new Clip(77,0,162,1,104,2,115,3,183,4,102,5,136,4,93,3,142,2,133,1,101,0,162),
            new Clip(78,0,155,1,147,2,125,3,116,4,123,5,245),
            new Clip(79,0,153,1,145,2,173,3,328,4,335,5,495,4,364,5,490),
            new Clip(80,0,135,1,183,2,254,3,332,4,363,5,1050)
        };
        static readonly Clip[] dawnClips={
            new Clip(81,0,116,1,122,2,155,3,212,4,310,5,416,4,213,3,203),
            new Clip(82,2,132,1,140,0,230,1,140,2,130,3,140,4,134,5,240,4,140,3,155),
            new Clip(83,0,112,1,174,2,113,3,117,2,90,3,110,4,134,3,103,4,177,5,442),
            new Clip(84,0,155,1,190,2,207,3,251,4,312,5,683,4,334,3,196,2,183,1,157,0,167),
            new Clip(85,0,149,1,131,2,113,3,123,4,152,3,135,2,143,3,119,4,141,5,420),
            new Clip(86,0,180,1,205,2,176,3,200,4,330,5,624,4,317,3,208,2,160,1,126),
            new Clip(87,0,102,1,95,2,93,3,101,4,97,5,94),
            new Clip(88,0,83,1,108,2,113,3,90,4,120,5,105),
            new Clip(89,0,317,1,222,2,189,3,265,2,282,3,217,4,305,5,743),
            new Clip(90,0,518,1,422,2,730,3,240,4,563,5,640),
            new Clip(91,0,284,1,300,2,427,3,454,4,322,5,675),
            new Clip(92,0,170,1,215,2,196,3,188,4,230,3,207,2,164,3,181,4,179,5,546),
            new Clip(93,0,181,1,215,2,255,3,323,4,509,5,472,4,325,3,183,2,154,1,163),
            new Clip(94,0,276,1,342,2,324,1,173,2,207,3,323,4,583,5,945),
            new Clip(95,0,190,1,203,2,210,3,167,4,175,5,345),
            new Clip(96,0,260,1,191,2,300,1,230,2,310,3,359,4,489,5,975),
            new Clip(97,0,165,1,197,2,260,3,310,4,353,5,864),
            new Clip(98,0,98,1,85,2,110,3,137,4,157,5,273),
            new Clip(99,0,500,1,450,2,530,3,610,4,575,5,695)
        };
        internal static Clip Get(Move m)
        {
            if(m>=Move.Expect && m<=Move.Dress)return dawnClips[m-Move.Expect];
            if(m>=Move.Chin && m<=Move.Bundle)return ResonanceClips[m-Move.Chin];
            if(m>=Move.BrushFur && m<=Move.Rice)return DayClips[m-Move.BrushFur];
            if(m>=Move.Beg && m<=Move.Dizzy)return SoulClips[m-Move.Beg];
            switch (m)
            {
                case Move.Rub: return Rub;
                case Move.Berry: return Berry;
                case Move.Wave: return Wave;
                case Move.Jump: return Jump;
                case Move.Ask: return Ask;
                case Move.Think: return Think;
                case Move.Peek: return Peek;
                case Move.Sleep: return Settle;
                case Move.Wake: return Wake;
                case Move.Right: return Right;
                case Move.Left: return Left;
                case Move.Stretch: return Stretch;
                case Move.Shy: return Shy;
                case Move.Sneak: return Sneak;
                case Move.HugTail: return HugTail;
                case Move.Present: return Present;
                case Move.Love: return Love;
                case Move.Yawn: return Yawn;
                case Move.Milk: return Milk;
                case Move.Fish: return Fish;
                case Move.Cream: return Cream;
                case Move.Belly: return Belly;
                case Move.Tail: return Tail;
                case Move.Carry: return Carry;
                case Move.Land: return Land;
                case Move.EarLeft: return EarLeft;
                case Move.EarRight: return EarRight;
                case Move.Cheek: return Cheek;
                case Move.Groom: return Groom;
                case Move.Scratch: return Scratch;
                case Move.Sneeze: return Sneeze;
                case Move.Tongue: return Tongue;
                case Move.GazeAway: return GazeAway;
                case Move.Nuzzle: return Nuzzle;
                case Move.Spring: return Blossom;
                case Move.Summer: return Melon;
                case Move.Autumn: return Maple;
                case Move.Winter: return Snowman;
                case Move.Wish: return Stardust;
                case Move.Code: return FxCode;
                case Move.Read: return FxRead;
                case Move.NightLight: return FxNightLight;
                case Move.Cake: return FxCake;
                case Move.Cheer: return FxCheer;
                case Move.Fireworks: return FxFireworks;
                case Move.Invite: return FxInvite;
                case Move.Pounce: return FxPounce;
                case Move.Cover: return FxCover;
                case Move.Comfort: return FxComfort;
                case Move.Embrace: return FxEmbrace;
                case Move.Wag: return FxWag;
                case Move.Slow: return FxSlow;
                case Move.Pajamas: return FxPajamas;
                case Move.StarForm: return FxStarForm;
                case Move.Water: return FxWater;
                case Move.Full: return FxFull;
                case Move.Camera: return FxCamera;
                case Move.Letter: return FxLetter;
                case Move.Album: return FxAlbum;
                case Move.Sniff: return FxSniff;
                case Move.Paw: return FxPaw;
                case Move.Quilt: return FxQuilt;
                case Move.Teddy: return FxTeddy;
                case Move.HideBox: return FxHideBox;
                case Move.Can: return FxCan;
                case Move.Watch: return FxWatch;
                case Move.Cozy: return FxCozy;
                default: return Idle;
            }
        }

        internal static Frame At(Move m, long elapsed)
        {
            if (m == Move.HugTail && elapsed >= HugTail.Duration)
                return new Frame(16,elapsed%17600>=16000 && elapsed%17600<16320 ? 4 : 5);
            if (m == Move.Sleep && elapsed >= Settle.Duration)
                return Nap.At(elapsed - Settle.Duration);
            return Get(m).At(elapsed);
        }
    }

    // Sixteen gaze sectors, clockwise from twelve o'clock. Keep a small
    // hysteresis band and use adjacent poses when crossing several sectors.
    internal sealed class Gaze
    {
        internal int Target = -1, Current = -1;
        private long nextTurn, circleStart, lastStep;
        private int travel;
        internal static int Delta(int from, int to) { return ((to - from + 24) % 16) - 8; }
        internal void Reset() { Current = Target = -1; travel = 0; nextTurn = 0; }
        internal bool Sample(double x, double y, long now)
        {
            double r2 = x*x + y*y;
            if (r2 < 14*14) { Reset(); return false; }
            double direction = (Math.Atan2(x, -y) * 8 / Math.PI + 16) % 16;
            int desired = ((int)Math.Floor(direction + 0.5)) % 16;
            if (Target >= 0)
            {
                double diff = Math.Abs(direction - Target);
                if (Math.Min(diff, 16 - diff) < 0.62) desired = Target;
            }
            if (r2 < 52*52 || now - circleStart > 4000 || now - lastStep > 700) travel = 0;
            bool complete = false;
            if (Target != desired && Target >= 0 && r2 >= 52*52)
            {
                int step = Delta(Target, desired);
                if (Math.Abs(step) > 3) travel = 0;
                else
                {
                    if (travel == 0 || Math.Sign(step) != Math.Sign(travel))
                    {
                        travel = 0;
                        circleStart = now;
                    }
                    travel += step;
                    lastStep = now;
                    complete = Math.Abs(travel) >= 15 && now - circleStart >= 290;
                    if (complete) travel = 0;
                }
            }
            Target = desired;
            if (Current < 0) Current = desired;
            if (Current != desired && now >= nextTurn)
            {
                int d = Delta(Current, desired);
                Current = (Current + 16 + Math.Sign(d) * (Math.Abs(d) > 4 ? 2 : 1)) % 16;
                nextTurn = now + 36;
            }
            return complete;
        }
    }
}
