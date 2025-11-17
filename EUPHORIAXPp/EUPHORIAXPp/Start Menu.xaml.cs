using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Interop;

namespace CustomShell
{
    public partial class StartMenu : Window
    {
        public StartMenu()
        {
            InitializeComponent();
            LoadApplications();
        }

        private void LoadApplications()
        {
            string startMenuPath = @"C:\ProgramData\Microsoft\Windows\Start Menu\Programs";

            if (!Directory.Exists(startMenuPath))
            {
                MessageBox.Show("Start Menu folder not found.");
                return;
            }

            foreach (var file in Directory.GetFiles(startMenuPath, "*.lnk", SearchOption.AllDirectories))
            {
                // Create horizontal panel for icon + text
                StackPanel panel = new StackPanel { Orientation = Orientation.Horizontal };

                // Try to extract icon
                try
                {
                    var icon = System.Drawing.Icon.ExtractAssociatedIcon(file);
                    if (icon != null)
                    {
                        Image iconImage = new Image
                        {
                            Source = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(24, 24)),
                            Width = 24,
                            Height = 24,
                            Margin = new Thickness(5)
                        };
                        panel.Children.Add(iconImage);
                    }
                }
                catch
                {
                    // Ignore icon errors
                }

                // Add app name
                TextBlock text = new TextBlock
                {
                    Text = Path.GetFileNameWithoutExtension(file),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(5)
                };
                panel.Children.Add(text);

                // Create button
                Button appButton = new Button { Content = panel, Margin = new Thickness(5) };
                appButton.Click += (s, e) =>
                {
                    try { Process.Start(file); }
                    catch { MessageBox.Show("Cannot open this application."); }
                };

                AppList.Children.Add(appButton);
            }

            // Add Uninstall button
            Button uninstallButton = new Button { Content = "Uninstall Custom Shell", Margin = new Thickness(10) };
            uninstallButton.Click += (s, e) =>
            {
                ShellManager.RestoreDefaultShell();
                MessageBox.Show("Shell restored to Explorer. Restart required.");
                Application.Current.Shutdown();
            };
            AppList.Children.Add(uninstallButton);
        }
    }
}