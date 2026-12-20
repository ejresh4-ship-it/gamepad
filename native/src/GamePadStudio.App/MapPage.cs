using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GamePadStudio.Core;

namespace GamePadStudio.App;

/// <summary>Visual mapping editor — capture by press, dead zones, sensitivity.</summary>
public partial class MapPage : UserControl
{
    private readonly MainViewModel _vm;
    private readonly bool _fa;
    private int? _capturing;
    private readonly StackPanel _rows = new();
    private readonly Dictionary<int, Border> _liveBtns = new();
    private DateTime _lastPaint = DateTime.MinValue;

    public MapPage(MainViewModel vm, bool fa)
    {
        _vm = vm;
        _fa = fa;
        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var stack = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };

        stack.Children.Add(new TextBlock
        {
            Text = fa ? "نقشه دکمه‌ها" : "Button mapping",
            FontSize = 22, FontWeight = FontWeights.Bold,
            Foreground = (Brush)FindResource("TextBrush"),
            Margin = new Thickness(0, 0, 0, 4),
        });
        stack.Children.Add(new TextBlock
        {
            Text = fa
                ? "روی دکمه سمت چپ کلیک کنید و بعد دکمه دلخواه روی دسته را فشار دهید."
                : "Click the left cell, then press the physical button you want to bind.",
            FontSize = 13, Foreground = (Brush)FindResource("SubTextBrush"),
            Margin = new Thickness(0, 0, 0, 16),
        });

        var grid = new Grid { Margin = new Thickness(0, 0, 0, 16) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var mapCard = new Border { Style = (Style)FindResource("CardBorder"), Margin = new Thickness(0, 0, 8, 0) };
        var mapStack = new StackPanel();
        for (var i = 0; i < 17; i++) mapStack.Children.Add(BuildRow(i));
        mapCard.Child = mapStack;
        Grid.SetColumn(mapCard, 0);
        grid.Children.Add(mapCard);

        // Right column: live input + stick config
        var rightStack = new StackPanel { Margin = new Thickness(8, 0, 0, 0) };
        var liveCard = new Border { Style = (Style)FindResource("CardBorder"), Margin = new Thickness(0, 0, 0, 16) };
        var liveRow = new StackPanel { Orientation = Orientation.Horizontal };
        for (var i = 0; i < 17; i++)
        {
            var b = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B)),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(6, 3, 6, 3),
                Margin = new Thickness(2, 0, 2, 0),
            };
            b.Child = new TextBlock { Text = i.ToString(), FontSize = 10, Foreground = (Brush)FindResource("SubTextBrush") };
            _liveBtns[i] = b;
            liveRow.Children.Add(b);
        }
        liveCard.Child = liveRow;
        rightStack.Children.Add(liveCard);

        var stickCard = new Border { Style = (Style)FindResource("CardBorder") };
        var stickStack = new StackPanel();
        stickStack.Children.Add(new TextBlock
        {
            Text = fa ? "آنالوگ چپ" : "Left stick",
            FontSize = 13, FontWeight = FontWeights.SemiBold,
            Foreground = (Brush)FindResource("TextBrush"), Margin = new Thickness(0, 0, 0, 8),
        });
        stickStack.Children.Add(BuildSlider(
            fa ? "ناحیه مرده" : "Dead zone", 0, 0.5,
            _vm.Mapping.GetStick(StickSide.Left).DeadZone,
            v => { var s = _vm.Mapping.Sticks["left"]; s.DeadZone = (float)v; }));
        stickStack.Children.Add(BuildSlider(
            fa ? "حساسیت" : "Sensitivity", 0.2, 2,
            _vm.Mapping.GetStick(StickSide.Left).Sensitivity,
            v => { var s = _vm.Mapping.Sticks["left"]; s.Sensitivity = (float)v; }));

        stickStack.Children.Add(new TextBlock
        {
            Text = fa ? "آنالوگ راست" : "Right stick",
            FontSize = 13, FontWeight = FontWeights.SemiBold,
            Foreground = (Brush)FindResource("TextBrush"),
            Margin = new Thickness(0, 16, 0, 8),
        });
        stickStack.Children.Add(BuildSlider(
            fa ? "ناحیه مرده" : "Dead zone", 0, 0.5,
            _vm.Mapping.GetStick(StickSide.Right).DeadZone,
            v => { var s = _vm.Mapping.Sticks["right"]; s.DeadZone = (float)v; }));
        stickStack.Children.Add(BuildSlider(
            fa ? "حساسیت" : "Sensitivity", 0.2, 2,
            _vm.Mapping.GetStick(StickSide.Right).Sensitivity,
            v => { var s = _vm.Mapping.Sticks["right"]; s.Sensitivity = (float)v; }));
        stickCard.Child = stickStack;
        rightStack.Children.Add(stickCard);

        Grid.SetColumn(rightStack, 1);
        grid.Children.Add(rightStack);
        stack.Children.Add(grid);

        scroll.Content = stack;
        Content = scroll;
    }

    private Border BuildRow(int i)
    {
        var row = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(0x14, 0x1C, 0x2E)),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(12, 8, 12, 8),
            Margin = new Thickness(0, 3, 0, 3),
        };
        var sp = new StackPanel { Orientation = Orientation.Horizontal };
        var name = new TextBlock
        {
            Text = $"{(_fa ? "دکمه فیزیکی" : "Physical")} {i + 1}",
            Width = 130,
            Foreground = (Brush)FindResource("TextBrush"),
            FontSize = 13,
            VerticalAlignment = VerticalAlignment.Center,
        };
        var bindBtn = new Button
        {
            Style = (Style)FindResource("NavButton"),
            Content = CurrentBind(i),
            FontSize = 12,
        };
        bindBtn.Click += (_, _) =>
        {
            _capturing = _capturing == i ? null : i;
            bindBtn.Content = _capturing == i
                ? (_fa ? "دکمه‌ای فشار دهید..." : "Press a button...")
                : CurrentBind(i);
        };
        sp.Children.Add(name);
        sp.Children.Add(bindBtn);
        row.Child = sp;
        _rows.Children.Add(row);
        return row;
    }

    private string CurrentBind(int i) =>
        _vm.Mapping.Buttons.TryGetValue(i.ToString(), out var v) && !string.IsNullOrEmpty(v)
            ? v
            : (_fa ? "بدون نقشه" : "Unmapped");

    private Slider BuildSlider(string label, double min, double max, double init, Action<double> set)
    {
        var sp = new StackPanel { Margin = new Thickness(0, 4, 0, 4) };
        var lbl = new TextBlock
        {
            Text = $"{label}: {init:F2}",
            FontSize = 12,
            Foreground = (Brush)FindResource("SubTextBrush"),
        };
        var s = new Slider
        {
            Minimum = min, Maximum = max, Value = init,
            IsSnapToTickEnabled = false,
        };
        s.ValueChanged += (_, _) =>
        {
            set(s.Value);
            lbl.Text = $"{label}: {s.Value:F2}";
        };
        sp.Children.Add(lbl);
        sp.Children.Add(s);
        return sp;
    }

    private void RefreshLive()
    {
        if ((DateTime.UtcNow - _lastPaint).TotalMilliseconds < 40) return;
        _lastPaint = DateTime.UtcNow;
        Dispatcher.BeginInvoke(() =>
        {
            var f = _vm.LastFrame;
            for (var i = 0; i < f.Buttons.Length; i++)
            {
                if (!_liveBtns.TryGetValue(i, out var b)) continue;
                b.Background = f.Buttons[i]
                    ? new SolidColorBrush(Color.FromArgb(0x60, 0x8B, 0x5C, 0xF6))
                    : new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B));
            }

            // Auto-capture when the user is in capture mode.
            if (_capturing is int idx)
            {
                for (var i = 0; i < f.Buttons.Length; i++)
                {
                    if (!f.Buttons[i]) continue;
                    _vm.Mapping.Buttons[idx.ToString()] = VirtualNameFor(i);
                    _capturing = null;
                    RefreshBindButtons();
                    break;
                }
            }
        });
    }

    private void RefreshBindButtons()
    {
        for (var i = 0; i < _rows.Children.Count; i++)
        {
            if (_rows.Children[i] is not Border b) continue;
            if (b.Child is not StackPanel sp || sp.Children.Count < 2) continue;
            if (sp.Children[1] is not Button btn) continue;
            btn.Content = CurrentBind(i);
        }
    }

    private static string VirtualNameFor(int physicalIndex) => physicalIndex switch
    {
        0 => "A", 1 => "B", 2 => "X", 3 => "Y",
        4 => "LB", 5 => "RB", 6 => "LT", 7 => "RT",
        8 => "BACK", 9 => "START", 10 => "LS", 11 => "RS",
        12 => "UP", 13 => "DOWN", 14 => "LEFT", 15 => "RIGHT",
        _ => "XBOX",
    };

    public void OnFrame() => RefreshLive();
}
