using System.Windows;

namespace CustomShell
{
    public partial class App : Application
    {
        // Optional: Handle global startup logic
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Example: Ensure app runs as administrator for shell changes
            if (!IsRunningAsAdministrator())
            {
                MessageBox.Show("Please run as Administrator to apply shell changes.", "Permission Required");
            }
        }

        private bool IsRunningAsAdministrator()
        {
            var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
            var principal = new System.Security.Principal.WindowsPrincipal(identity);
            return principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
        }
    }
}