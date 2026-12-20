using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GamePadStudio.Core;

namespace GamePadStudio.App;

/// <summary>Main dashboard: pad status, console art, start/stop emulation.</summary>
public partial class HomePage : UserControl
{
    private readonly MainViewModel _vm;
    private readonly bool _fa;
    private readonly Action _goPick;
    private readonly Action _goMap;

    private readonly TextBlock _padName = new();
    private readonly Ellipse _padDot = new() { Width = 10, Height = 10 };
    private readonly Ellipse _emuDot = new() { Width = 10, Height = 10 };
    private readonly TextBlock _emuText = new();
    private readonly TextBlock _drvText = new();
    private readonly StackPanel _liveButtons = new() { Orientation = Orientation.Horizontal };
    private readonly TextBlock _consoleName = new();

    public HomePage(MainViewModel vm, bool fa, Action goPick, Action goMap)
    {
        _vm = vm;
        _fa = fa;
        _goPick = goPick;
        _goMap = goMap;
        Build();
        Update();
    }

    private void Build()
    {
        var root = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var stack = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };

        // Hero row
        var hero = new Grid { Margin = new Thickness(0, 0, 0, 20) };
        hero.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        hero.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        // Console art card — reflects the selected target console.
        var artCard = new Border { Style = (Style)FindResource("CardBorder"), Margin = new Thickness(0, 0, 12, 0) };
        var artStack = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };
        var consoleDef = ConsoleCatalog.Find(_vm.SelectedConsole) ?? ConsoleCatalog.Consoles[0];
        var artText = new TextBlock
        {
            Text = _fa ? consoleDef.NameFa : consoleDef.Name,
            FontSize = 22, FontWeight = FontWeights.Bold,
            Foreground = new SolidColorBrush(Colors.White),
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        var artGlyph = new TextBlock
        {
            Text = "🎮",
            FontSize = 96,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 12),
        };
        artStack.Children.Add(artGlyph);
        artStack.Children.Add(artText);
        artCard.Child = artStack;
        Grid.SetColumn(artCard, 0);

        // Status card
        var statusCard = new Border { Style = (Style)FindResource("CardBorder"), Margin = new Thickness(12, 0, 0, 0) };
        var statusStack = new StackPanel();

        statusStack.Children.Add(MakeRow(_padDot, _padName));
        statusStack.Children.Add(MakeRow(_emuDot, _emuText));
        statusStack.Children.Add(MakeRow(new Ellipse { Width = 10, Height = 10, Fill = Brushes.Gray }, _drvText));

        var btnRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 16, 0, 0) };
        var startBtn = new Button
        {
            Style = (Style)FindResource("PrimaryButton"),
            Content = _fa ? "شروع شبیه‌سازی" : "Start Emulation",
            Margin = new Thickness(0, 0, 8, 0),
        };
        startBtn.Click += (_, _) =>
        {
            var ok = _vm.StartEmulation();
            if (!ok)
                MessageBox.Show(
                    _fa ? "درایور ViGEmBus نصب نیست. شبیه‌سازی واقعی بدون درایور ممکن نیست."
                        : "ViGEmBus driver is not installed. Real emulation cannot start without it.",
                    "GamePad Studio", MessageBoxButton.OK, MessageBoxImage.Warning);
            Update();
        };
        var stopBtn = new Button
        {
            Style = (Style)FindResource("DangerButton"),
            Content = _fa ? "توقف شبیه‌سازی" : "Stop Emulation",
        };
        stopBtn.Click += (_, _) => { _vm.StopEmulation(); Update(); };
        btnRow.Children.Add(startBtn);
        btnRow.Children.Add(stopBtn);
        statusStack.Children.Add(btnRow);

        var pickBtn = new Button
        {
            Style = (Style)FindResource("NavButton"),
            Content = _fa ? "تغییر کنسول مقصد →" : "Change target console →",
            Margin = new Thickness(0, 12, 0, 0),
        };
        pickBtn.Click += (_, _) => _goPick();
        statusStack.Children.Add(pickBtn);

        statusCard.Child = statusStack;
        Grid.SetColumn(statusCard, 1);
        hero.Children.Add(artCard);
        hero.Children.Add(statusCard);
        stack.Children.Add(hero);

        // Live input card
        var liveCard = new Border { Style = (Style)FindResource("CardBorder") };
        var liveStack = new StackPanel();
        liveStack.Children.Add(new TextBlock
        {
            Text = _fa ? "نمایش زنده ورودی" : "Live input",
            FontSize = 14, FontWeight = FontWeights.SemiBold,
            Foreground = (Brush)FindResource("SubTextBrush"),
            Margin = new Thickness(0, 0, 0, 12),
        });
        liveStack.Children.Add(_liveButtons);
        liveCard.Child = liveStack;
        stack.Children.Add(liveCard);

        root.Content = stack;
        Content = root;
    }

    private StackPanel MakeRow(Ellipse dot, TextBlock text)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 4) };
        text.Foreground = (Brush)FindResource("TextBrush");
        text.VerticalAlignment = VerticalAlignment.Center;
        sp.Children.Add(dot);
        sp.Children.Add(new TextBlock { Text = "  ", FontSize = 8 });
        sp.Children.Add(text);
        return sp;
    }

    private void Update()
    {
        _padName.Text = _vm.PhysicalConnected
            ? $"{_vm.PhysicalDeviceName} ({_vm.PhysicalVidPid})"
            : (_fa ? "دسته‌ای وصل نیست" : "No controller connected");
        _padDot.Fill = _vm.PhysicalConnected
            ? new SolidColorBrush(Color.FromRgb(0x22, 0xC5, 0x5E))
            : new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55));

        _emuText.Text = _vm.EmulationRunning
            ? (_fa ? "شبیه‌سازی فعال: " : "Emulation running: ") + _vm.VirtualDeviceName
            : (_fa ? "غیرفعال" : "Idle");
        _emuDot.Fill = _vm.EmulationRunning
            ? new SolidColorBrush(Color.FromRgb(0x38, 0xBD, 0xF8))
            : new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55));

        _drvText.Text = _vm.DriverStatus == "ok"
            ? (_fa ? "درایور ViGEmBus آماده است" : "ViGEmBus driver ready")
            : (_fa ? "درایور ViGEmBus نصب نیست" : "ViGEmBus driver missing");
    }

    private DateTime _lastPaint = DateTime.MinValue;

    private void RefreshLive()
    {
        if ((DateTime.UtcNow - _lastPaint).TotalMilliseconds < 40) return;
        _lastPaint = DateTime.UtcNow;
        Dispatcher.BeginInvoke(() =>
        {
            _liveButtons.Children.Clear();
            var f = _vm.LastFrame;
            for (var i = 0; i < f.Buttons.Length; i++)
            {
                var pressed = f.Buttons[i];
                var b = new Border
                {
                    Background = pressed
                        ? new SolidColorBrush(Color.FromArgb(0x50, 0x8B, 0x5C, 0xF6))
                        : new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B)),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 4, 10, 4),
                    Margin = new Thickness(3, 0, 3, 0),
                };
                b.Child = new TextBlock
                {
                    Text = i.ToString(),
                    Foreground = pressed ? Brushes.Violet : (Brush)FindResource("SubTextBrush"),
                    FontSize = 11,
                };
                _liveButtons.Children.Add(b);
            }
            Update();
        });
    }
}
