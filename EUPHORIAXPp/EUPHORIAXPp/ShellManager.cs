using Microsoft.Win32;
using System.Reflection;

namespace CustomShell
{
    public static class ShellManager
    {
        public static void SetCustomShell()
        {
            string exePath = Assembly.GetExecutingAssembly().Location;
            RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", true);
            key.SetValue("Shell", exePath);
        }

        public static void RestoreDefaultShell()
        {
            RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon", true);
            key.SetValue("Shell", "explorer.exe");
        }
    }
}