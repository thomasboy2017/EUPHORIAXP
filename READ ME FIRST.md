

FOLLOW THE INSTRUCTIONS EXACTLY **(WARNING: SET UP A RESTORE POINT BEFORE INSTALLING ON MAIN PC, AS IT MAY CRASH UPON BOOTUP AND MAKE YOUR COMPUTER UNUSABLE)**



Open in Visual Studio.

Replace texture.png with your desired image.

Build → Publish → win-x64 → Single File.

Run InstallShell.ps1 as Administrator.

Restart → Your custom shell replaces the Windows taskbar.

**Use Ctrl + Alt + R at any time to instantly restore Explorer.**

Or run UninstallShell.ps1 to uninstall



Important note of context: This was a scientific experiment to see if someone with little coding experience could develop a universal interface compatible with Windows using Copilot AI. As such, this program is open-source, and I strongly encourage anyone with expertise in software development to contribute to improving the application as needed.



Recommended System Requirements



Dual Core Processor with 4 or More Threads at 2GHz

8GB memory

1 GB of available storage space

Windows 11



**THIS IS EXPERIMENTAL SOFTWARE**



**param(**

    **\[string]$ProjectPath = "C:\\CustomShell",**

    **\[string]$PublishPath = "C:\\CustomShell\\publish"**

**)**



**Write-Host "Building project..."**

**dotnet publish $ProjectPath -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true -o $PublishPath**



**$exePath = Join-Path $PublishPath "CustomShell.exe"**

**Write-Host "Setting CustomShell as Windows shell..."**

**Set-ItemProperty "HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Winlogon" -Name Shell -Value $exePath**



**Write-Host "Done! Restart your PC to apply changes."**







**Write-Host "Restoring Explorer as Windows shell..."**

**Set-ItemProperty "HKLM:\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Winlogon" -Name Shell -Value "explorer.exe"**

**Write-Host "Done! Restart your PC to apply changes."**



