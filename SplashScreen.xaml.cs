using System.Windows;
using System.Threading.Tasks;

namespace CustomShell
{
    public partial class SplashScreen : Window
    {
        public SplashScreen()
        {
            InitializeComponent();
        }

        public async Task ShowForDuration(int milliseconds)
        {
            this.Show();
            await Task.Delay(milliseconds);
            this.Close();
        }
    }
}
