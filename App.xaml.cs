using System.Windows;

namespace CustomShell
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Show splash screen before main window
            SplashScreen splash = new SplashScreen();
            await splash.ShowForDuration(3000); // Show for 3 seconds

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
