using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace CustomShell
{
    public partial class MainWindow : Window
    {
        private StartMenu startMenu;

        // Hotkey constants
        private const int WM_HOTKEY = 0x0312;
        private const int MOD_CONTROL = 0x0002;
        private const int MOD_ALT = 0x0001;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        public MainWindow()
        {
            InitializeComponent();

            // Ask user before replacing shell
            if (MessageBox.Show("Replace Windows shell with CustomShell?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                ShellManager.SetCustomShell();
            }

            // Clock update
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => ClockText.Text = DateTime.Now.ToString("HH:mm");
            timer.Start();

            startMenu = new StartMenu();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!startMenu.IsVisible)
            {
                startMenu.Left = 0;
                startMenu.Top = SystemParameters.PrimaryScreenHeight - 400;
                startMenu.Show();
            }
            else
            {
                startMenu.Hide();
            }
        }

        private void OpenBrowser_Click(object sender, RoutedEventArgs e) => Process.Start("chrome.exe");
        private void OpenExplorer_Click(object sender, RoutedEventArgs e) => Process.Start("explorer.exe");
        private void OpenMedia_Click(object sender, RoutedEventArgs e) => Process.Start("wmplayer.exe");

        private void Taskbar_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                foreach (var file in files) Process.Start(file);
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var source = PresentationSource.FromVisual(this) as HwndSource;
            source.AddHook(WndProc);
            RegisterHotKey(source.Handle, 1, MOD_CONTROL | MOD_ALT, (int)System.Windows.Input.KeyInterop.VirtualKeyFromKey(System.Windows.Input.Key.R));
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY && wParam.ToInt32() == 1)
            {
                ShellManager.RestoreDefaultShell();
                Process.Start("explorer.exe");
                Application.Current.Shutdown();
            }
            return IntPtr.Zero;
        }
    }
}
