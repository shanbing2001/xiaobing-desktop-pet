using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Automation;

namespace Xiaobing
{
    internal sealed partial class LinkWindow
    {
        sealed partial class IceChat
        {
            IceMemoryBook memoryBook;
            internal bool memoryEdited;
            MemoryPanel memoryPanel;
            string memoryWarning;
            bool ReadMemories(bool refresh)
            {
                if(closed)return false;
                if((!refresh || memoryPanel!=null) && memoryBook!=null)return true;
                try{memoryBook=IceMemoryBook.Load();memoryWarning=null;return true;}
                catch(InvalidOperationException error){memoryBook=null;memoryWarning=error.Message;return false;}
            }
            internal int MemoryCount(){return ReadMemories(false)?memoryBook.Count:0;}
            internal bool MemoryEnabled(){return ReadMemories(false)&&memoryBook.Enabled;}
            internal string MemoryPrompt(string currentQuestion)
            {
                if(string.IsNullOrWhiteSpace(currentQuestion))return "";
                if(!ReadMemories(true))throw new InvalidOperationException(memoryWarning);
                return memoryBook.Prompt(currentQuestion,DateTime.Today);
            }
            internal void OpenMemory(string suggestion)
            {
                if(closed||Busy)return;
                CloseMemory();
                main.Visibility=form.Visibility=Visibility.Collapsed;
                ReadMemories(true);
                memoryPanel=new MemoryPanel(this,memoryBook,suggestion);
                body.Children.Add(memoryPanel.Surface);
            }
            internal void CloseMemory()
            {
                if(memoryEdited){
                    foreach(var slot in session.Slots){
                        slot.Thread.Context.Reset();slot.Thread.MemoryApproved=false;
                    }
                    memoryEdited=false;
                }
                if(memoryPanel!=null){body.Children.Remove(memoryPanel.Surface);memoryPanel=null;}
                memoryBook=null;memoryWarning=null;
            }

            sealed class MemoryPanel
            {
                internal readonly Canvas Surface=new Canvas{Name="IceMemory",Width=694,Height=388};
                readonly IceChat chat;
                readonly IceMemoryBook book;
                readonly TextBlock counter,scope,title,length;
                readonly TextBox query,editor,date;
                readonly ComboBox category;
                readonly CheckBox sharing,privateOnly;
                readonly StackPanel list=new StackPanel();
                readonly ScrollViewer scroll;
                readonly Button clear,erase,save;
                IceMemoryFact selected;
                string originalText,originalDay;
                int originalKind;
                bool originalPrivate;
                const string Rose="#9A444F",Slate="#325576",White="#FFFFFF",Sea="#156865";
                static readonly string[] colors={"#E4EFFD","#FCE9DB","#D6F3EB","#EFE8FC","#E8EEF3"};
                static readonly string[] inks={"#295D8B","#914B26","#17675B","#664A98","#495F71"};
                TextBlock Label(string value,int x,int y,double size=13,string color=Slate,bool bold=false)
                {return At(Surface,Text(value,size,color,bold),x,y);}
                TextBox Box(string name,string tip,int x,int y,int w,int h,int max,bool multiline=false)
                {
                    var border=Card(Surface,x,y,w,h,White);
                    border.CornerRadius=new CornerRadius(10);
                    border.BorderThickness=new Thickness(1);border.BorderBrush=Ink("#C7DDEE");
                    var box=new TextBox{Name=name,BorderThickness=new Thickness(),Background=Brushes.Transparent,
                        Foreground=Ink(dark),FontSize=13,Padding=new Thickness(7,4,6,4),
                        IsUndoEnabled=false,ToolTip=tip,MaxLength=max,AcceptsReturn=multiline,
                        VerticalContentAlignment=multiline?VerticalAlignment.Top:VerticalAlignment.Center,
                        VerticalScrollBarVisibility=multiline?ScrollBarVisibility.Auto:ScrollBarVisibility.Hidden,
                        TextWrapping=multiline?TextWrapping.Wrap:TextWrapping.NoWrap};
                    box.GotKeyboardFocus+=delegate{border.BorderBrush=Ink("#378FA9");};
                    box.LostKeyboardFocus+=delegate{border.BorderBrush=Ink("#C7DDEE");};
                    AutomationProperties.SetName(box,tip);
                    border.Child=box;
                    return box;
                }
                void Placeholder(TextBox box,string value,int x,int y)
                {
                    var note=Label(value,x,y,12,"#70869D");
                    note.IsHitTestVisible=false;
                    box.TextChanged+=delegate{note.Visibility=box.Text.Length==0?Visibility.Visible:Visibility.Collapsed;};
                }
                internal MemoryPanel(IceChat owner,IceMemoryBook source,string suggestion)
                {
                    chat=owner;book=source;
                    Label("记忆簿",3,6,20,navy,true);
                    counter=Label("",82,13,13,Sea,true);
                    sharing=At(Surface,new CheckBox{Name="MemShare",Content="允许 AI 参考相关记忆",FontSize=14,
                        IsChecked=source!=null&&source.Enabled},199,1);
                    scope=Label("",199,24,12,sub);
                    ActionBtn(Surface,"返回聊天","MemBack",585,1,109,38,Back);
                    if(book==null)
                    {
                        sharing.IsEnabled=false;
                        Card(Surface,0,55,694,323,"#ECF3FB");
                        At(Surface,chat.window.Pic(97,4,112),291,82);
                        Label("记忆暂时打不开",274,199,18,navy,true);
                        Label("请使用保存时的 Windows 账户。小冰不会读取原存档或覆盖这份记忆。",137,241,13);
                        ActionBtn(Surface,"重新读取","MemRetry",288,285,118,40,()=>chat.OpenMemory(suggestion),navy,White);
                        chat.Note(chat.memoryWarning,true);return;
                    }
                    Card(Surface,0,52,354,293,"#EAF2FA");
                    Card(Surface,364,52,330,293,"#E6F4F2");
                    query=Box("MemSearch","搜索记忆、分类或日期",12,64,242,34,60);
                    Placeholder(query,"搜索内容、分类或日期",22,73);
                    ActionBtn(Surface,"＋ 新增","MemNew",263,64,79,34,()=>Choose(null),"#D3E7F8",navy);
                    scroll=At(Surface,new ScrollViewer{Width=336,Height=230,Content=list,
                        HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,VerticalScrollBarVisibility=ScrollBarVisibility.Auto},12,106);
                    query.TextChanged+=delegate{Rows();scroll.ScrollToTop();};
                    title=Label("写一条记忆",380,66,16,Sea,true);
                    length=Label("",604,70,12,sub);length.Width=72;length.TextAlignment=TextAlignment.Right;
                    Label("分类",381,96,12,Slate,true);Label("日期",513,96,12,Slate,true);
                    category=At(Surface,new ComboBox{Name="MemKind",ItemsSource=IceMemoryBook.Kinds,Width=121,Height=32,
                        VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(6,2,4,2),FontSize=13},380,116);
                    AutomationProperties.SetName(category,"记忆分类");
                    date=Box("MemDay","日期，例如 2026-12-27",512,116,166,32,10);
                    editor=Box("MemText","想让小冰记住的一件事",380,158,298,84,2400,true);
                    Placeholder(editor,"例如，我喜欢没加糖的热可可。",390,167);
                    editor.TextChanged+=delegate{Measure();};
                    privateOnly=At(Surface,new CheckBox{Name="MemPrivate",Content="仅本机保留，永不发给 AI",FontSize=13,
                        ToolTip="即使上方开关已开启，这条也不会作为记忆发送。"},381,254);
                    erase=ActionBtn(Surface,"删除此条","MemDelete",380,289,103,40,Delete,"#FDE8E9",Rose);
                    save=ActionBtn(Surface,"保存记忆","MemSave",380,289,298,40,Save,Sea,White);
                    Label("使用当前 Windows 账户加密保存。换电脑或账户后需重新填写。",4,362,12,sub);
                    clear=ActionBtn(Surface,"清空记忆","MemClear",591,352,103,34,ClearAll,"#FBECEF",Rose);
                    sharing.Click+=delegate
                    {
                        bool desired=sharing.IsChecked==true;
                        TryChange(()=>book.Share(desired),desired?"已允许 AI 参考匹配的记忆。开启开关本身不会发送消息。":"已关闭。后续请求不会附加长期记忆。");
                        sharing.IsChecked=book.Enabled;
                        Refresh();
                    };
                    Select(null,suggestion);
                    if(editor.Text.Length>IceMemoryBook.MaxText)
                        chat.Note("草稿超过 160 字，请保留最想记住的内容，缩短后再保存。",true);
                    else chat.Note(String.IsNullOrWhiteSpace(suggestion)?"只记录你主动保存的内容。选中左侧记忆即可编辑，请勿填写密钥或密码。":
                        "这是待确认的草稿。请核对分类、日期和内容，点击「保存记忆」后才会记录。");
                }
                void Refresh()
                {
                    counter.Text=book.Count+" / "+IceMemoryBook.Capacity+" 条";
                    scope.Text=book.Enabled?"可用 "+book.Allowed+" 条，每次向当前模型发送最多 3 条匹配的记忆。":
                        "当前不发送。开启后每次最多向当前模型发送 3 条。";
                    clear.IsEnabled=book.Count>0||book.Enabled;
                    Rows();
                }
                void Rows()
                {
                    list.Children.Clear();
                    string term=query.Text.Trim();
                    foreach(var row in book.Rows)
                    {
                        if((row.Label+" "+row.Date+" "+row.Text).IndexOf(term,StringComparison.OrdinalIgnoreCase)<0)continue;
                        var item=row;
                        bool active=selected==row;
                        var c=new Canvas{Width=300,Height=57};
                        var kind=At(c,new Border{CornerRadius=new CornerRadius(7),Background=Ink(colors[row.Category]),
                            Padding=new Thickness(7,2,7,2),Child=Text(row.Label,12,inks[row.Category],true)},1,4);
                        At(c,Text(row.Date,12,sub),77,7);
                        At(c,Text(row.Private?"仅本机":(active?"编辑中":"编辑  ›"),12,row.Private?Rose:Sea,true),248,7);
                        var detail=At(c,Text(row.Text,13,dark),4,32);detail.Width=289;detail.TextTrimming=TextTrimming.CharacterEllipsis;
                        var btn=new Button{Content=c,Height=68,Margin=new Thickness(0,1,5,6),Padding=new Thickness(),ToolTip=row.Text,
                            Background=Ink(active?"#F5FFFC":White),BorderBrush=Ink(active?"#38978E":"#FFFFFF")};
                        AutomationProperties.SetName(btn,row.Label+"  "+row.Text);
                        btn.Click+=delegate{Choose(item);};list.Children.Add(btn);
                    }
                    if(list.Children.Count==0)
                    {
                        var blank=new Canvas{Width=322,Height=206};
                        At(blank,chat.window.Pic(97,4,108),107,8);
                        var title=At(blank,Text(term==""?"想让我记住什么？":"没有匹配的记忆",16,navy,true),0,122);
                        title.Width=322;title.TextAlignment=TextAlignment.Center;
                        var help=At(blank,Text(term==""?"在右边写下第一条，保存后就会出现在这里。":"试试其他关键词，或清空搜索框。",12,sub),0,151);
                        help.Width=322;help.TextAlignment=TextAlignment.Center;
                        list.Children.Add(blank);
                    }
                }
                void Measure()
                {
                    int n=editor.Text.Length;
                    length.Text=n+" / "+IceMemoryBook.MaxText;
                    length.Foreground=Ink(n>IceMemoryBook.MaxText?Rose:sub);
                    save.IsEnabled=n<=IceMemoryBook.MaxText&&!String.IsNullOrWhiteSpace(editor.Text);
                }
                void Select(IceMemoryFact row,string suggestion="")
                {
                    selected=row;
                    bool editing=row!=null;
                    string draft=IceMemoryFact.Clean(suggestion);
                    originalKind=editing?row.Category:IceMemoryBook.Guess(draft);
                    originalText=editing?row.Text:"";
                    originalDay=editing?row.Date:(IceMemoryBook.DateIn(draft,DateTime.Today)??DateTime.Today)
                        .ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
                    originalPrivate=editing&&row.Private;
                    title.Text=editing?"编辑记忆":draft.Length>0?"确认这条记忆":"写一条记忆";
                    category.SelectedIndex=originalKind;date.Text=originalDay;editor.Text=editing?row.Text:draft;
                    privateOnly.IsChecked=originalPrivate;
                    erase.Visibility=editing?Visibility.Visible:Visibility.Collapsed;
                    Canvas.SetLeft(save,editing?493:380);save.Width=editing?185:298;save.Content=editing?"保存修改":"保存记忆";
                    Measure();Refresh();
                }
                bool Dirty()
                {
                    return editor.Text!=originalText || category.SelectedIndex!=originalKind ||
                        date.Text!=originalDay || privateOnly.IsChecked!=originalPrivate;
                }
                bool Confirm(string message)
                {
#if VERIFY
                    return MemoryTestConfirm;
#else
                    return MessageBox.Show(chat.window,message,"长期记忆",MessageBoxButton.YesNo,
                        MessageBoxImage.Question,MessageBoxResult.No)==MessageBoxResult.Yes;
#endif
                }
                void Choose(IceMemoryFact item)
                {
                    if(item!=null&&selected==item)return;
                    if(Dirty()&&!Confirm("有尚未保存的内容。要放弃这些修改吗？"))return;
                    Select(item);editor.Focus();
                    chat.Note(item==null?"写下一件事。你可以指定日期，或选择仅保存在本机。":"修改后请点击「保存修改」。");
                }
                void Back()
                {
                    if(Dirty()&&!Confirm("这条记忆还没保存。要放弃修改并返回聊天吗？"))return;
                    chat.CloseMemory();chat.ReturnFromMemory();
                }
                bool TryChange(Action change,string note)
                {
                    try{change();chat.memoryEdited=true;chat.Note(note);return true;}
                    catch(InvalidOperationException e){chat.Note(e.Message,true);return false;}
                    catch(Exception){chat.Note("本次更改未保存，请检查本机设置目录的权限。",true);return false;}
                }
                void Save()
                {
                    DateTime day;
                    if(!DateTime.TryParseExact(date.Text.Trim(),"yyyy-M-d",CultureInfo.InvariantCulture,DateTimeStyles.None,out day))
                    {chat.Note("请填写有效日期，例如 2026-12-27。",true);return;}
                    var item=new IceMemoryFact(category.SelectedIndex,editor.Text,day,privateOnly.IsChecked==true);
                    if(selected!=null && item.Text==selected.Text && item.Day==selected.Day &&
                        item.Private==selected.Private && item.Category==selected.Category)
                    {chat.Note("内容没有变化。");return;}
                    if(!TryChange(()=>book.Put(selected,item),item.Private?"已加密保存在本机，这条记忆不会发给 AI。":
                        book.Enabled?"已保存。提问时，匹配这条记忆才会附上它。":"已保存在本机，当前不会发给 AI。"))return;
                    query.Clear();Select(null);scroll.ScrollToTop();
                }
                void Delete()
                {
                    if(selected==null||!Confirm("确定删除所选记忆？删除后无法恢复。"))return;
                    if(TryChange(()=>book.Remove(selected),"已删除所选记忆。"))
                    {sharing.IsChecked=book.Enabled;Select(null);}
                }
                void ClearAll()
                {
                    if(!Confirm("确定删除全部 "+book.Count+" 条长期记忆并关闭发送开关？此操作无法恢复。聊天、养成存档和连接设置会保留。"))return;
                    if(!TryChange(book.Clear,"已清空全部长期记忆，发送开关已关闭。"))return;
                    sharing.IsChecked=false;query.Clear();Select(null);
                }
            }
#if VERIFY
            internal static bool MemoryTestConfirm {get;set;}
#endif
        }
    }
}
