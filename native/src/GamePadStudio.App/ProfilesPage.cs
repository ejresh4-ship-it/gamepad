using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using GamePadStudio.Core;

namespace GamePadStudio.App;

/// <summary>Game profiles: save, load, delete, import, export.</summary>
public partial class ProfilesPage : UserControl
{
    private readonly MainViewModel _vm;
    private readonly bool _fa;

    public ProfilesPage(MainViewModel vm, bool fa)
    {
        _vm = vm;
        _fa = fa;
        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var stack = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };

        stack.Children.Add(new TextBlock
        {
            Text = fa ? "پروفایل‌های بازی" : "Game profiles",
            FontSize = 22, FontWeight = FontWeights.Bold,
            Foreground = (Brush)FindResource("TextBrush"),
            Margin = new Thickness(0, 0, 0, 16),
        });

        // Save row
        var saveCard = new Border { Style = (Style)FindResource("CardBorder"), Margin = new Thickness(0, 0, 0, 16) };
        var saveGrid = new Grid();
        saveGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        saveGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        saveGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var nameBox = new TextBox
        {
            Margin = new Thickness(0, 0, 8, 0),
            Padding = new Thickness(8, 6, 8, 6),
            Background = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B)),
            Foreground = (Brush)FindResource("TextBrush"),
            BorderBrush = new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55)),
        };
        var gameBox = new TextBox
        {
            Margin = new Thickness(8, 0, 8, 0),
            Padding = new Thickness(8, 6, 8, 6),
            Background = new SolidColorBrush(Color.FromRgb(0x1E, 0x29, 0x3B)),
            Foreground = (Brush)FindResource("TextBrush"),
            BorderBrush = new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55)),
        };
        Grid.SetColumn(nameBox, 0);
        Grid.SetColumn(gameBox, 1);

        var saveBtn = new Button
        {
            Style = (Style)FindResource("PrimaryButton"),
            Content = fa ? "ذخیره پروفایل" : "Save profile",
            Margin = new Thickness(8, 0, 0, 0),
        };
        saveBtn.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(nameBox.Text)) return;
            _vm.SaveProfile(nameBox.Text.Trim(), gameBox.Text.Trim());
            nameBox.Clear();
            gameBox.Clear();
            Rebuild();
        };
        Grid.SetColumn(saveBtn, 2);

        saveGrid.Children.Add(nameBox);
        saveGrid.Children.Add(gameBox);
        saveGrid.Children.Add(saveBtn);
        saveCard.Child = saveGrid;
        stack.Children.Add(saveCard);

        var listCard = new Border { Style = (Style)FindResource("CardBorder") };
        var listStack = new StackPanel();
        var impBtn = new Button
        {
            Style = (Style)FindResource("NavButton"),
            Content = fa ? "ورود پروفایل از فایل" : "Import from file",
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 10),
        };
        impBtn.Click += (_, _) =>
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "JSON|*.json" };
            if (dlg.ShowDialog() != true) return;
            try { _vm.Store.ImportFile(dlg.FileName); _vm.ReloadProfiles(); Rebuild(); }            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "GamePad Studio", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        };
        listStack.Children.Add(impBtn);

        var listPanel = new StackPanel();
        listStack.Children.Add(listPanel);
        listCard.Child = listStack;
        stack.Children.Add(listCard);

        scroll.Content = stack;
        Content = scroll;
        _listPanel = listPanel;
        Rebuild();
    }

    private readonly StackPanel _listPanel;

    private void Rebuild()
    {
        _listPanel.Children.Clear();
        if (_vm.Profiles.Count == 0)
        {
            _listPanel.Children.Add(new TextBlock
            {
                Text = _fa ? "هنوز پروفایلی ذخیره نشده است." : "No profiles saved yet.",
                Foreground = (Brush)FindResource("SubTextBrush"),
                HorizontalAlignment = HorizontalAlignment.Center,
                Padding = new Thickness(0, 20, 0, 20),
            });
            return;
        }

        foreach (var prof in _vm.Profiles)
        {
            var row = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(0x14, 0x1C, 0x2E)),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12, 8, 12, 8),
                Margin = new Thickness(0, 3, 0, 3),
            };
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(new TextBlock
            {
                Text = prof.Name + (string.IsNullOrEmpty(prof.GameName) ? "" : $" — {prof.GameName}"),
                FontWeight = FontWeights.SemiBold,
                Foreground = (Brush)FindResource("TextBrush"),
                VerticalAlignment = VerticalAlignment.Center,
                Width = 280,
                TextTrimming = TextTrimming.CharacterEllipsis,
            });

            var loadBtn = new Button
            {
                Style = (Style)FindResource("NavButton"),
                Content = _fa ? "بارگذاری" : "Load",
                Margin = new Thickness(4, 0, 4, 0),
            };
            loadBtn.Click += (_, _) => { _vm.LoadProfile(prof); };
            sp.Children.Add(loadBtn);

            var expBtn = new Button
            {
                Style = (Style)FindResource("NavButton"),
                Content = _fa ? "خروجی" : "Export",
                Margin = new Thickness(4, 0, 4, 0),
            };
            expBtn.Click += (_, _) =>
            {
                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = prof.Name + ".json",
                    Filter = "JSON|*.json",
                };
                if (dlg.ShowDialog() == true) _vm.Store.Export(prof, dlg.FileName);
            };
            sp.Children.Add(expBtn);

            var delBtn = new Button
            {
                Style = (Style)FindResource("DangerButton"),
                Content = _fa ? "حذف" : "Delete",
                Margin = new Thickness(4, 0, 0, 0),
                Padding = new Thickness(14, 6, 14, 6),
            };
            delBtn.Click += (_, _) => { _vm.DeleteProfile(prof); Rebuild(); };
            sp.Children.Add(delBtn);

            row.Child = sp;
            _listPanel.Children.Add(row);
        }
    }
}
