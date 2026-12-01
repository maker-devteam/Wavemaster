using System.Windows;

namespace Wavemaster
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 起動時にFFmpegのチェック
            await ProgramStartup.CheckAndDownloadFFmpegAsync();

            // メインウィンドウを表示
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
