using System.Windows.Controls;
using System.Windows.Markup;

namespace Xiaobing
{
    // Scope the studio controls to this view. Keep standard ComboBox, Slider,
    // Thumb and Popup parts so keyboard input and automation stay available.
    internal static class StudioChrome106
    {
        internal static readonly ControlTemplate Drop=(ControlTemplate)XamlReader.Parse(@"
<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ComboBox'>
    <Grid>
        <Border x:Name='field' BorderThickness='1' CornerRadius='9' Background='White' BorderBrush='#BCD6E4'/>
        <ContentPresenter VerticalAlignment='Center' Margin='10,0,24,0' IsHitTestVisible='False'
            Content='{TemplateBinding SelectionBoxItem}' ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}'/>
        <Path Data='M0,0 L4,4 8,0' Stroke='#416881' StrokeLineJoin='Round' StrokeThickness='1.6'
            VerticalAlignment='Center' HorizontalAlignment='Right' Margin='0,0,11,0'/>
        <ToggleButton Focusable='False' ClickMode='Press' Cursor='Hand'
            IsChecked='{Binding IsDropDownOpen, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}'>
            <ToggleButton.Template>
                <ControlTemplate TargetType='ToggleButton'><Border Background='Transparent'/></ControlTemplate>
            </ToggleButton.Template>
        </ToggleButton>
        <Popup x:Name='PART_Popup' Placement='Bottom' AllowsTransparency='True' Focusable='False'
            IsOpen='{Binding IsDropDownOpen, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}'>
            <Border CornerRadius='9' Background='White' Padding='4' BorderThickness='1' BorderBrush='#93BAD1'
                MinWidth='{Binding ActualWidth, RelativeSource={RelativeSource TemplatedParent}}'
                MaxHeight='{TemplateBinding MaxDropDownHeight}'>
                <ScrollViewer x:Name='DropDownScrollViewer' CanContentScroll='True' VerticalScrollBarVisibility='Auto'
                    HorizontalScrollBarVisibility='Disabled'>
                    <ItemsPresenter x:Name='ItemsPresenter' KeyboardNavigation.DirectionalNavigation='Contained'/>
                </ScrollViewer>
            </Border>
        </Popup>
    </Grid>
    <ControlTemplate.Triggers>
        <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='field' Property='BorderBrush' Value='#448AA9'/></Trigger>
        <Trigger Property='IsKeyboardFocusWithin' Value='True'><Setter TargetName='field' Property='BorderBrush' Value='#247A88'/></Trigger>
        <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='.55'/></Trigger>
    </ControlTemplate.Triggers>
</ControlTemplate>");

        internal static readonly ControlTemplate Ruler=(ControlTemplate)XamlReader.Parse(@"
<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Slider'>
    <Grid Background='Transparent'>
        <TickBar x:Name='marks' Placement='Bottom' Height='4' ReservedSpace='16'
            VerticalAlignment='Bottom' Fill='#759CB6' Minimum='{TemplateBinding Minimum}'
            Maximum='{TemplateBinding Maximum}' TickFrequency='{TemplateBinding TickFrequency}'/>
        <Border Margin='7,0' Height='5' Background='#C5D8E7' CornerRadius='3'/>
        <Track x:Name='PART_Track'>
            <Track.DecreaseRepeatButton>
                <RepeatButton Command='Slider.DecreaseLarge'>
                    <RepeatButton.Template>
                        <ControlTemplate TargetType='RepeatButton'>
                            <Grid Background='Transparent'><Border Height='5' Margin='7,0,-8,0' CornerRadius='3' Background='#208784'/></Grid>
                        </ControlTemplate>
                    </RepeatButton.Template>
                </RepeatButton>
            </Track.DecreaseRepeatButton>
            <Track.Thumb>
                <Thumb Width='16' Cursor='Hand'>
                    <Thumb.Template>
                        <ControlTemplate TargetType='Thumb'>
                            <Grid Background='Transparent'>
                                <Ellipse Width='16' Height='16' Fill='White' Stroke='#176965' StrokeThickness='2.5'/>
                                <Ellipse Width='5' Height='5' Fill='#176965'/>
                            </Grid>
                        </ControlTemplate>
                    </Thumb.Template>
                </Thumb>
            </Track.Thumb>
            <Track.IncreaseRepeatButton>
                <RepeatButton Command='Slider.IncreaseLarge'>
                    <RepeatButton.Template>
                        <ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate>
                    </RepeatButton.Template>
                </RepeatButton>
            </Track.IncreaseRepeatButton>
        </Track>
    </Grid>
    <ControlTemplate.Triggers>
        <Trigger Property='TickPlacement' Value='None'><Setter TargetName='marks' Property='Visibility' Value='Collapsed'/></Trigger>
        <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='.55'/></Trigger>
    </ControlTemplate.Triggers>
</ControlTemplate>");
    }
}
