using System.Windows;

namespace GamePadStudio.App;

public partial class App : Application
{
    public App()
    {
        // Loads the compiled resource dictionary (brushes, button styles).
        InitializeComponent();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var win = new MainWindow();
        win.Show();
    }
}
