using System.Windows;

namespace Wavemaster
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            await ProgramStartup.CheckAndDownloadFFmpegAsync();

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
