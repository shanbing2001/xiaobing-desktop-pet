using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Xiaobing
{
    internal static class StudioPlaybackChecks106
    {
        internal static void Timing(Action<bool,string> check){
            int singles=0,stories=0,frames=0;
            foreach(int id in Enum.GetValues(typeof(Move)).Cast<Move>().Select(m=>(int)m).Concat(Trail111.Stories)){
                var state=new StudioPlayback106(id,false);
                int count=state.Count;
                if(id<Trail111.Walk){singles++;check(count==30,"studio 30 positions per action");}
                else{stories++;check(count>30,"studio complete story");}
                check(state.Index==0 && state.Time==0 && !state.Playing,"studio still first sample");
                double last=-1;
                for(int index=0;index<count;index++){
                    frames++;
                    state.Seek(index);
                    double stamp=state.Time;
                    check(state.Index==index && stamp>last && stamp<state.Duration,
                        "studio seek roundtrip, id "+id+" frame "+index);
                    if(id<Trail111.Walk)
                        check(Math.Abs(stamp-state.Duration*index/30.0)<.0001,"studio exact frame spacing");
                    state.Advance(100);
                    check(!state.Playing && state.Time==stamp,"studio paused sample cannot drift");
                    state.Step(1);
                    check(state.Index==(index+1)%count,"studio next frame");
                    state.Step(-1);
                    check(state.Index==index && state.Time==stamp,"studio previous frame");
                    last=stamp;
                }
                state.Loop=false;state.Step(1);
                check(state.Time==last && state.Index==count-1,"studio stop at final pose");
                state.Toggle();state.Advance(state.Duration+17);
                check(!state.Playing && state.Finished && state.Time==last,"studio play once");
                state.Toggle();
                check(state.Time==0 && state.Playing && !state.Finished,"studio replay from end");
                state.Advance(12.75);
                check(state.Time==12.75,"studio playback allows fractional times");
                int shown=state.Index;state.Toggle();
                check(!state.Playing && state.Index==shown,"studio pause snaps to displayed frame");
                state.Seek(0);state.Step(-1);check(state.Time==0,"studio non-loop first frame");
                state.Loop=true;state.Restart();state.Advance(2.0*state.Duration+23.75);
                check(state.Time==23.75 && state.Playing,"studio loop keeps fractional remainder");
                state.Seek(count-1);state.Select(id);
                check(state.Index==count-1,"studio reselect keeps sample");
                state.Select(id==(int)Move.Idle?(int)Move.Wave:(int)Move.Idle);
                check(state.Time==0 && state.Index==0,"studio new action resets position");
            }
            Console.WriteLine("Studio timeline: "+singles+" individual actions, "+stories+" sequences, "+frames+" sample round trips");
        }

        static void Render(LinkWindow w,string output,int percent,Action<bool,string> check){
            var root=w.Root;
            root.Measure(new Size(root.Width,root.Height));root.Arrange(new Rect(root.DesiredSize));root.UpdateLayout();
            double scale=percent/100.0;
            var image=new RenderTargetBitmap((int)Math.Ceiling(root.Width*scale),(int)Math.Ceiling(root.Height*scale),
                                            96*scale,96*scale,PixelFormats.Pbgra32);
            image.Render(root);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));
            using(var file=File.Create(Path.Combine(output,"Studio106-"+percent+".png")))png.Save(file);
            foreach(var c in w.Body.Children.OfType<FrameworkElement>().Where(e=>e.Visibility==Visibility.Visible)){
                double x=Canvas.GetLeft(c),y=Canvas.GetTop(c);
                check(c.ActualWidth>0 && c.ActualHeight>0 && Math.Floor(x*scale)>=0 && Math.Floor(y*scale)>=0 &&
                      Math.Ceiling((x+c.ActualWidth)*scale)<=Math.Ceiling(w.Body.Width*scale) &&
                      Math.Ceiling((y+c.ActualHeight)*scale)<=Math.Ceiling(w.Body.Height*scale),
                    "studio view bounds "+percent+"% "+c.Name+" "+c.GetType().Name);
            }
        }

        internal static void Panel(LinkWindow w,string output,Action<bool,string> check){
            var kids=w.Body.Children.OfType<FrameworkElement>().ToList();
            Action<string> press=name=>kids.OfType<Button>().Single(b=>b.Name==name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var frame=kids.OfType<TextBlock>().Single(b=>b.Name=="Frame111");
            var bar=kids.OfType<Slider>().Single(b=>b.Name=="Seek111");
            var loop=kids.OfType<CheckBox>().Single(b=>b.Name=="Loop111");
            var play=kids.OfType<Button>().Single(b=>b.Name=="Play111");
            var previous=kids.OfType<Button>().Single(b=>b.Name=="Previous111");
            var next=kids.OfType<Button>().Single(b=>b.Name=="Next111");
            var clips=kids.OfType<ComboBox>().Single(b=>b.Name=="Clip111");
            var group=kids.OfType<ComboBox>().Single(b=>b.Name=="Group111");
            var speed=kids.OfType<ComboBox>().Single(b=>b.Name=="Speed111");
            check(frame.Text=="帧 12 / 30" && (string)play.Content=="播放","studio scrubber pauses");
            foreach(int percent in new[]{100,125,150,200})Render(w,output,percent,check);
            foreach(var box in kids.OfType<ComboBox>())
                check(box.Template.FindName("PART_Popup",box) is Popup,"studio popup "+box.Name);
            var track=(Track)bar.Template.FindName("PART_Track",bar);
            check(bar.IsSnapToTickEnabled && bar.IsMoveToPointEnabled && bar.TickFrequency==1 &&
                  track.Maximum==29 && track.Thumb.ActualWidth>0,"studio tick geometry");
            double start=track.Thumb.ActualWidth/2,spacing=(track.ActualWidth-2*start)/29;
            for(int j=0;j<30;j++){
                double at=track.ValueFromPoint(new Point(start+j*spacing,track.ActualHeight/2));
                check(Math.Abs(at-j)<.001,"studio draggable tick "+j);
            }
            track.Thumb.RaiseEvent(new DragDeltaEventArgs(spacing*2,0){RoutedEvent=Thumb.DragDeltaEvent});
            check(bar.Value==13 && frame.Text=="帧 14 / 30","studio thumb drag seeks two frames");
            bar.Value=29;press("Next111");
            check(bar.Value==0 && frame.Text=="帧 01 / 30","studio wraps to first");
            press("Previous111");check(bar.Value==29 && frame.Text=="帧 30 / 30","studio wraps to final");
            loop.IsChecked=false;loop.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));
            check(previous.IsEnabled && !next.IsEnabled,"studio non-loop end");
            bar.Value=0;check(!previous.IsEnabled && next.IsEnabled,"studio non-loop start");
            bar.Value=7.5;check(bar.Value==8 && frame.Text=="帧 09 / 30","studio fractional scrub");
            speed.SelectedIndex=0;press("Reset111");
            check(bar.Value==0 && (string)play.Content=="暂停","studio restart at slow speed");
            press("Play111");check((string)play.Content=="播放","studio play toggle");
            loop.IsChecked=true;loop.RaiseEvent(new RoutedEventArgs(CheckBox.ClickEvent));speed.SelectedIndex=2;
            group.SelectedIndex=3;
            check(clips.Items.Count==119 && (string)clips.SelectedItem=="挥爪","studio single action filter");
            group.SelectedIndex=1;
            check(clips.Items.Count==4 && bar.Maximum==Motion106.StoryCount(Trail111.Walk)-1,"studio story filter");
            group.SelectedIndex=0;
        }
    }
}
