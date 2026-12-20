using System.Windows;
using System.Windows.Controls;
using GamePadStudio.Core;

namespace GamePadStudio.App;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();
    private bool _langIsFa = true;

    public MainWindow()
    {
        InitializeComponent();
        _vm.FrameUpdated += () =>
        {
            RefreshLive();
            if (PageHost.Content is MapPage mp) mp.OnFrame();
        };
        ShowHome();
    }

    private void NavHome_Click(object s, RoutedEventArgs e) => ShowHome();
    private void NavPick_Click(object s, RoutedEventArgs e) => ShowPick();
    private void NavMap_Click(object s, RoutedEventArgs e) => ShowMap();
    private void NavCal_Click(object s, RoutedEventArgs e) => PageHost.Content = new CalibratePage(_vm, _langIsFa);
    private void NavProfiles_Click(object s, RoutedEventArgs e) => ShowProfiles();
    private void NavDiag_Click(object s, RoutedEventArgs e) => ShowDiag();

    private void LangToggle_Click(object s, RoutedEventArgs e)
    {
        _langIsFa = !_langIsFa;
        LangToggle.Content = _langIsFa ? "EN" : "فا";
        FlowDirection = _langIsFa ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        ShowHome(); // simplest refresh of captions
    }

    private void ShowHome()
    {
        PageHost.Content = new HomePage(_vm, _langIsFa, ShowPick, ShowMap);
    }

    private void ShowPick() => PageHost.Content = new PickPage(_vm, _langIsFa, ShowMap);
    private void ShowMap() => PageHost.Content = new MapPage(_vm, _langIsFa);
    private void ShowProfiles() => PageHost.Content = new ProfilesPage(_vm, _langIsFa);
    private void ShowDiag() => PageHost.Content = new DiagPage(_vm, _langIsFa);

    private void RefreshLive()
    {
        var f = _vm.LastFrame;
        var any = f.Buttons.Length > 0 && f.Buttons.Any(b => b);
        StatusText.Text = _vm.PhysicalConnected
            ? $"{_vm.PhysicalDeviceName} ({_vm.PhysicalVidPid}){(any ? " — در حال فشار" : "")}"
            : "دسته‌ای وصل نیست";
    }
}
