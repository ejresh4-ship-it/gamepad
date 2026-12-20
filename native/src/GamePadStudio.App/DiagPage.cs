using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GamePadStudio.Core;

namespace GamePadStudio.App;

/// <summary>Diagnostics: driver status, hardware id, support matrix, rumble test.</summary>
public partial class DiagPage : UserControl
{
    private readonly MainViewModel _vm;
    private readonly bool _fa;

    public DiagPage(MainViewModel vm, bool fa)
    {
        _vm = vm;
        _fa = fa;
        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var stack = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };

        stack.Children.Add(new TextBlock
        {
            Text = fa ? "عیب‌یابی و وضعیت" : "Diagnostics",
            FontSize = 22, FontWeight = FontWeights.Bold,
            Foreground = (Brush)FindResource("TextBrush"),
            Margin = new Thickness(0, 0, 0, 16),
        });

        var statusCard = new Border { Style = (Style)FindResource("CardBorder"), Margin = new Thickness(0, 0, 0, 16) };
        var statusStack = new StackPanel();
        statusStack.Children.Add(Row(
            fa ? "درایور ViGEmBus" : "ViGEmBus driver",
            vm.DriverStatus == "ok" ? (fa ? "آماده" : "Ready") : (fa ? "نصب نیست" : "Missing"),
            vm.DriverStatus == "ok"));
        statusStack.Children.Add(Row(
            fa ? "دسته فیزیکی" : "Physical pad",
            vm.PhysicalConnected
                ? $"{vm.PhysicalDeviceName} ({vm.PhysicalVidPid})"
                : (fa ? "وصل نیست" : "Not connected"),
            vm.PhysicalConnected));
        statusStack.Children.Add(Row(
            fa ? "HidHide" : "HidHide",
            fa ? "در صورت نصب، دسته فیزیکی را از بازی‌ها پنهان می‌کند" : "Hides the physical pad from games when installed",
            true));
        statusCard.Child = statusStack;
        stack.Children.Add(statusCard);

        var rumbleCard = new Border { Style = (Style)FindResource("CardBorder"), Margin = new Thickness(0, 0, 0, 16) };
        var rumbleStack = new StackPanel();
        rumbleStack.Children.Add(new TextBlock
        {
            Text = fa ? "آزمون لرزش و شدت آن" : "Rumble test & intensity",
            FontSize = 14, FontWeight = FontWeights.SemiBold,
            Foreground = (Brush)FindResource("SubTextBrush"),
            Margin = new Thickness(0, 0, 0, 8),
        });

        var intensityLbl = new TextBlock
        {
            Text = $"{(fa ? "شدت لرزش" : "Intensity")}: {vm.Engine.RumbleIntensity}%",
            FontSize = 12,
            Foreground = (Brush)FindResource("SubTextBrush"),
        };
        var intensity = new Slider
        {
            Minimum = 0, Maximum = 100, Value = vm.Engine.RumbleIntensity,
            Margin = new Thickness(0, 0, 0, 8),
        };
        intensity.ValueChanged += (_, _) =>
        {
            vm.SetRumbleIntensity((int)intensity.Value);
            intensityLbl.Text = $"{(fa ? "شدت لرزش" : "Intensity")}: {(int)intensity.Value}%";
        };
        rumbleStack.Children.Add(intensityLbl);
        rumbleStack.Children.Add(intensity);

        var rumbleBtn = new Button
        {
            Style = (Style)FindResource("PrimaryButton"),
            Content = fa ? "آزمون لرزش دسته فیزیکی" : "Test physical pad rumble",
            Margin = new Thickness(0, 0, 0, 8),
        };
        rumbleBtn.Click += (_, _) =>
        {
            var intensityFactor = (intensity.Value / 100.0);
            var ok = vm.TestRumble((byte)(255 * intensityFactor), (byte)(180 * intensityFactor), 600);
            MessageBox.Show(
                ok
                    ? (fa ? "دستور لرزش ارسال شد. اگر دسته موتور لرزش داشته باشد، می‌لرزد."
                          : "Rumble command sent. If the pad has motors, it vibrates now.")
                    : (fa ? "این دسته فرمان لرزش قابل ارسال ندارد (کالیبراسیون لازم است یا موتور ندارد)."
                          : "This pad has no sendable rumble report (run calibration, or it has no motors)."),
                "GamePad Studio", MessageBoxButton.OK,
                ok ? MessageBoxImage.Information : MessageBoxImage.Warning);
        };
        rumbleStack.Children.Add(rumbleBtn);

        var ds4Btn = new Button
        {
            Style = (Style)FindResource("NavButton"),
            Content = fa ? "تست دسته مجازی DualShock 4" : "Test virtual DualShock 4",
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        ds4Btn.Click += (_, _) =>
        {
            var ok = vm.Engine.StartDualShock4();
            MessageBox.Show(
                ok
                    ? (fa ? $"دسته مجازی DualShock 4 ساخته شد: {vm.Engine.VirtualDeviceName}"
                          : $"Virtual DualShock 4 attached: {vm.Engine.VirtualDeviceName}")
                    : (fa ? "درایور در دسترس نیست." : "Driver not available."),
                "GamePad Studio", MessageBoxButton.OK,
                ok ? MessageBoxImage.Information : MessageBoxImage.Warning);
        };
        rumbleStack.Children.Add(ds4Btn);
        rumbleCard.Child = rumbleStack;
        stack.Children.Add(rumbleCard);

        // Support matrix
        var matrixCard = new Border { Style = (Style)FindResource("CardBorder") };
        var matrixStack = new StackPanel();
        matrixStack.Children.Add(new TextBlock
        {
            Text = fa ? "ماتریس پشتیبانی" : "Support matrix",
            FontSize = 14, FontWeight = FontWeights.SemiBold,
            Foreground = (Brush)FindResource("SubTextBrush"),
            Margin = new Thickness(0, 0, 0, 10),
        });
        foreach (var c in ConsoleCatalog.Consoles)
        {
            matrixStack.Children.Add(Row(
                _fa ? c.NameFa : c.Name,
                c.Compat == Compatibility.Full
                    ? (fa ? "شبیه‌سازی کامل" : "Full emulation")
                    : (fa ? "پیاده‌سازی نشده" : "Not implemented"),
                c.Compat == Compatibility.Full));
        }
        matrixCard.Child = matrixStack;
        stack.Children.Add(matrixCard);

        scroll.Content = stack;
        Content = scroll;
    }

    private StackPanel Row(string label, string value, bool ok)
    {
        var sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 4) };
        var dot = new Ellipse
        {
            Width = 9, Height = 9,
            Fill = ok
                ? new SolidColorBrush(Color.FromRgb(0x22, 0xC5, 0x5E))
                : new SolidColorBrush(Color.FromRgb(0xF4, 0x3F, 0x5E)),
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 8, 0),
        };
        var lbl = new TextBlock
        {
            Text = label, Width = 180, FontSize = 13,
            Foreground = (Brush)FindResource("SubTextBrush"),
            VerticalAlignment = VerticalAlignment.Center,
        };
        var val = new TextBlock
        {
            Text = value, FontSize = 13,
            Foreground = (Brush)FindResource("TextBrush"),
            VerticalAlignment = VerticalAlignment.Center,
        };
        sp.Children.Add(dot);
        sp.Children.Add(lbl);
        sp.Children.Add(val);
        return sp;
    }
}
