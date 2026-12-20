using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GamePadStudio.Core;

namespace GamePadStudio.App;

/// <summary>
/// Calibration wizard: learns the physical pad's real HID report layout by
/// asking the user to press each control and recording which byte/bit changed
/// in the RAW report. Result is stored per VID/PID and used by the input
/// parser from then on. Without this step the parser falls back to
/// common-layout heuristics.
/// </summary>
public partial class CalibratePage : UserControl
{
    private readonly MainViewModel _vm;
    private readonly bool _fa;

    private DeviceCalibration _cal = new();
    private byte[]? _baseline;
    private bool _awaiting;
    private int _step;

    private readonly TextBlock _status = new();
    private readonly TextBlock _rawDump = new()
    {
        FontFamily = new FontFamily("Consolas"),
        FontSize = 11,
        Foreground = new SolidColorBrush(Color.FromRgb(0x7D, 0xD3, 0xFC)),
    };

    private static readonly (int slot, string fa, string en)[] ButtonSteps =
    {
        (0, "دکمه ۱", "Button 1"),
        (1, "دکمه ۲", "Button 2"),
        (2, "دکمه ۳", "Button 3"),
        (3, "دکمه ۴", "Button 4"),
        (4, "شانه چپ LB/L1", "Left shoulder LB/L1"),
        (5, "شانه راست RB/R1", "Right shoulder RB/R1"),
        (8, "دکمه Select/Back", "Select/Back"),
        (9, "دکمه Start/Options", "Start/Options"),
        (10, "کلیک آنالوگ چپ L3", "Left stick click L3"),
        (11, "کلیک آنالوگ راست R3", "Right stick click R3"),
        (16, "دکمه مرکزی Home/PS", "Home/PS button"),
    };

    private static readonly (string name, string fa, string en)[] AxisSteps =
    {
        ("lx", "آنالوگ چپ به راست", "Left stick left-right"),
        ("ly", "آنالوگ چپ بالا پایین", "Left stick up-down"),
        ("rx", "آنالوگ راست به راست", "Right stick left-right"),
        ("ry", "آنالوگ راست بالا پایین", "Right stick up-down"),
        ("lt", "اهرم چپ LT/L2 (کامل فشار دهید)", "Left trigger LT/L2 (pull fully)"),
        ("rt", "اهرم راست RT/R2 (کامل فشار دهید)", "Right trigger RT/R2 (pull fully)"),
    };

    public CalibratePage(MainViewModel vm, bool fa)
    {
        _vm = vm;
        _fa = fa;
        var stack = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };

        stack.Children.Add(new TextBlock
        {
            Text = fa ? "کالیبراسیون دسته" : "Controller calibration",
            FontSize = 22, FontWeight = FontWeights.Bold,
            Foreground = (Brush)FindResource("TextBrush"),
            Margin = new Thickness(0, 0, 0, 8),
        });
        stack.Children.Add(new TextBlock
        {
            Text = fa
                ? "برای هر مرحله، کنترل خواسته‌شده را فشار دهید. برنامه byte و bit واقعی گزارش USB را یاد می‌گیرد و ذخیره می‌کند."
                : "For each step, press the requested control. The app learns the real USB report byte and bit, then saves it.",
            TextWrapping = TextWrapping.Wrap,
            FontSize = 13, Foreground = (Brush)FindResource("SubTextBrush"),
            Margin = new Thickness(0, 0, 0, 16),
        });

        _status.FontSize = 16;
        _status.FontWeight = FontWeights.SemiBold;
        _status.Foreground = (Brush)FindResource("AccentBlueBrush");
        _status.Margin = new Thickness(0, 0, 0, 12);
        _status.Text = fa ? "آماده." : "Ready.";
        stack.Children.Add(_status);

        var dumpCard = new Border { Style = (Style)FindResource("CardBorder"), Margin = new Thickness(0, 0, 0, 12) };
        dumpCard.Child = _rawDump;
        stack.Children.Add(dumpCard);

        var btnRow = new StackPanel { Orientation = Orientation.Horizontal };
        var startBtn = new Button
        {
            Style = (Style)FindResource("PrimaryButton"),
            Content = fa ? "شروع کالیبراسیون" : "Start calibration",
            Margin = new Thickness(0, 0, 8, 0),
        };
        startBtn.Click += (_, _) => StartCalibration();
        var skipBtn = new Button
        {
            Style = (Style)FindResource("NavButton"),
            Content = fa ? "رد شدن" : "Skip",
            Margin = new Thickness(0, 0, 8, 0),
        };
        skipBtn.Click += (_, _) => { _awaiting = false; NextStep(); };
        var saveBtn = new Button
        {
            Style = (Style)FindResource("PrimaryButton"),
            Content = fa ? "ذخیره" : "Save",
        };
        saveBtn.Click += (_, _) => SaveCalibration();
        btnRow.Children.Add(startBtn);
        btnRow.Children.Add(skipBtn);
        btnRow.Children.Add(saveBtn);
        stack.Children.Add(btnRow);

        var scroll = new ScrollViewer { Content = stack, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        Content = scroll;

        // Wire to the live HidInputSource, if one is connected.
        AttachRaw();
        _vm.FrameUpdated += OnFrameUpdated;
        Unloaded += (_, _) => _vm.FrameUpdated -= OnFrameUpdated;
    }

    private void OnFrameUpdated() => Dispatcher.BeginInvoke(AttachRaw);

    private HidInputSource? _hooked;

    private void AttachRaw()
    {
        var src = _vm.PhysicalSource as HidInputSource;
        if (src is null || ReferenceEquals(src, _hooked)) return;
        if (_hooked is not null) _hooked.RawReport -= OnRaw;
        _hooked = src;
        src.RawReport += OnRaw;
    }

    private void StartCalibration()
    {
        // Learn for whichever pad is actually connected (priority: MX312S).
        if (_vm.PhysicalSource is HidInputSource hidSrc && hidSrc.VendorId != 0)
        {
            _cal = new DeviceCalibration { Vid = hidSrc.VendorId, Pid = hidSrc.ProductId };
        }
        else
        {
            _cal = new DeviceCalibration { Vid = 0x0079, Pid = 0x0006 };
        }
        _baseline = null;
        _step = 0;
        NextStep();
    }

    private void NextStep()
    {
        _awaiting = false;
        _step++;
        var total = ButtonSteps.Length + AxisSteps.Length + 1;

        if (_step > total)
        {
            UpdateStatus(_fa ? "کالیبراسیون کامل شد. ذخیره کنید." : "Calibration complete. Save now.");
            return;
        }
        _awaiting = true;

        string prompt = _step <= ButtonSteps.Length
            ? (_fa ? ButtonSteps[_step - 1].fa : ButtonSteps[_step - 1].en)
            : _step <= ButtonSteps.Length + AxisSteps.Length
                ? (_fa ? AxisSteps[_step - ButtonSteps.Length - 1].fa : AxisSteps[_step - ButtonSteps.Length - 1].en)
                : (_fa ? "دکمه جهت‌ها به بالا (D-pad UP)" : "D-pad UP");

        var verb = _fa ? " را فشار دهید…" : " — press it now…";
        UpdateStatus($"{_step}/{total}: {prompt}{verb}");
    }

    private void OnRaw(byte[] report)
    {
        if (!_awaiting) return;
        Dispatcher.BeginInvoke(() =>
        {
            _rawDump.Text = HexDump(report);

            if (_baseline is null)
            {
                _baseline = (byte[])report.Clone();
                return;
            }

            var diffs = new List<(int byteIdx, byte oldV, byte newV)>();
            var n = Math.Min(_baseline.Length, report.Length);
            for (var i = 0; i < n; i++)
            {
                if (_baseline[i] != report[i])
                    diffs.Add((i, _baseline[i], report[i]));
            }
            if (diffs.Count == 0) return;

            if (_step <= ButtonSteps.Length)
            {
                var s = ButtonSteps[_step - 1];
                var d = diffs[0];
                var bit = BitOf(d.oldV, d.newV);
                _cal.Buttons.RemoveAll(b => b.Slot == s.slot);
                _cal.Buttons.Add(new ButtonCal { Slot = s.slot, ByteIndex = d.byteIdx, Bit = bit });
                _baseline = (byte[])report.Clone();
                NextStep();
            }
            else if (_step <= ButtonSteps.Length + AxisSteps.Length)
            {
                var s = AxisSteps[_step - ButtonSteps.Length - 1];
                var d = diffs[0];
                // Guess the axis encoding from how far the value moved.
                var kind = GuessAxisType(d.oldV, d.newV);
                _cal.Axes.RemoveAll(a => a.Name == s.name);
                _cal.Axes.Add(new AxisCal { Name = s.name, ByteIndex = d.byteIdx, Type = kind });
                _baseline = (byte[])report.Clone();
                NextStep();
            }
            else
            {
                var d = diffs[0];
                _cal.Hat = new HatCal { Present = true, ByteIndex = d.byteIdx };
                _baseline = (byte[])report.Clone();
                NextStep();
            }
        });
    }

    private static int BitOf(byte oldV, byte newV)
    {
        var xored = (byte)(oldV ^ newV);
        for (var b = 0; b < 8; b++)
        {
            if ((xored & (1 << b)) != 0) return b;
        }
        return 0;
    }

    private static string GuessAxisType(byte oldV, byte newV)
    {
        // A clean single-byte jump with center near 128 suggests u8; small deltas
        // within one byte also fit u8. Full 16-bit detection needs two adjacent
        // bytes changing; we conservatively pick u8 (the common case on cheap pads)
        // and let the user fix it by re-running calibration if sticks feel wrong.
        return "u8";
    }

    private static string HexDump(byte[] report)
    {
        var sb = new System.Text.StringBuilder();
        for (var i = 0; i < report.Length; i += 16)
        {
            sb.Append($"{i,4:X4}: ");
            for (var j = 0; j < 16 && i + j < report.Length; j++)
                sb.Append($"{report[i + j]:X2} ");
            sb.AppendLine();
        }
        return sb.ToString();
    }

    private void SaveCalibration()
    {
        if (_cal.Buttons.Count == 0 && _cal.Axes.Count == 0)
        {
            MessageBox.Show(
                _fa ? "هنوز چیزی برای ذخیره نیست." : "Nothing to save yet.",
                "GamePad Studio", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        CalibrationStore.Save(_cal);
        _vm.ApplyCalibration(_cal);
        UpdateStatus(_fa ? "ذخیره شد و بلافاصله اعمال شد." : "Saved and applied immediately.");
    }

    private void UpdateStatus(string s) => _status.Text = s;
}
