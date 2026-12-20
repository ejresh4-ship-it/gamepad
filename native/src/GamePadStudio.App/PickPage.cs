using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GamePadStudio.Core;

namespace GamePadStudio.App;

/// <summary>Console picker cards — statuses reflect real capability.</summary>
public partial class PickPage : UserControl
{
    private readonly MainViewModel _vm;
    private readonly bool _fa;
    private readonly Action _goMap;

    public PickPage(MainViewModel vm, bool fa, Action goMap)
    {
        _vm = vm;
        _fa = fa;
        _goMap = goMap;
        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var wrap = new WrapPanel { Margin = new Thickness(0, 0, 0, 20) };

        foreach (var def in ConsoleCatalog.Consoles)
        {
            wrap.Children.Add(BuildCard(def));
        }
        scroll.Content = wrap;
        Content = scroll;
    }

    private Border BuildCard(ConsoleDef def)
    {
        var card = new Border
        {
            Style = (Style)FindResource("CardBorder"),
            Width = 300,
            Margin = new Thickness(0, 0, 16, 16),
        };
        var stack = new StackPanel();

        stack.Children.Add(new TextBlock
        {
            Text = "🎮",
            FontSize = 44,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 8),
        });
        stack.Children.Add(new TextBlock
        {
            Text = _fa ? def.NameFa : def.Name,
            FontSize = 17, FontWeight = FontWeights.Bold,
            Foreground = (Brush)FindResource("TextBrush"),
            HorizontalAlignment = HorizontalAlignment.Center,
        });

        var isFull = def.Compat == Compatibility.Full;
        var badge = new Border
        {
            Background = isFull
                ? new SolidColorBrush(Color.FromArgb(0x28, 0x22, 0xC5, 0x5E))
                : new SolidColorBrush(Color.FromArgb(0x28, 0xF5, 0x9E, 0x0B)),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(10, 3, 10, 3),
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 8, 0, 8),
        };
        badge.Child = new TextBlock
        {
            Text = isFull
                ? (_fa ? "شبیه‌سازی کامل" : "Full emulation")
                : (_fa ? "پیاده‌سازی نشده" : "Not implemented"),
            FontSize = 11, FontWeight = FontWeights.Bold,
            Foreground = isFull
                ? new SolidColorBrush(Color.FromRgb(0x4A, 0xDE, 0x80))
                : new SolidColorBrush(Color.FromRgb(0xFF, 0xC1, 0x4A)),
        };
        stack.Children.Add(badge);

        stack.Children.Add(new TextBlock
        {
            Text = _fa ? def.NotesFa : def.Notes,
            TextWrapping = TextWrapping.Wrap,
            FontSize = 12,
            Foreground = (Brush)FindResource("SubTextBrush"),
            Margin = new Thickness(0, 0, 0, 12),
        });

        var selectBtn = new Button
        {
            Style = (Style)FindResource("PrimaryButton"),
            Content = _fa ? "انتخاب" : "Select",
        };
        selectBtn.Click += (_, _) =>
        {
            if (!MainViewModel.IsEmulatable(def.Id))
            {
                MessageBox.Show(
                    _fa
                        ? $"شبیه‌سازی {(_fa ? def.NameFa : def.Name)} در این نسخه واقعا پیاده‌سازی نشده است. فقط هدف‌های ایکس‌باکس ۳۶۰ و پلی‌استیشن ۴ (دسته مجازی DualShock 4) کار می‌کنند."
                        : $"{def.Name} emulation is genuinely not implemented in this build. Only the Xbox 360 and PlayStation 4 (virtual DualShock 4) targets work.",
                    "GamePad Studio", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var ok = _vm.StartConsole(def.Id);
            if (!ok)
            {
                MessageBox.Show(
                    _fa
                        ? "درایور ViGEmBus در دسترس نیست. ابتدا آن را نصب کنید."
                        : "The ViGEmBus driver is not available. Install it first.",
                    "GamePad Studio", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _goMap();
        };
        stack.Children.Add(selectBtn);

        card.Child = stack;
        return card;
    }
}
