using System;
using System.Globalization;
using System.Threading;
using System.Windows;

namespace Wavemaster
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            // 多言語対応の初期設定（必要に応じて設定ファイルやOSの言語から読み込み可能）
            // 例としてデフォルトロケールを維持、または特定の言語を強制適用する場合はここで設定します
            // Thread.CurrentThread.CurrentUICulture = new CultureInfo("ja-JP");

            try
            {
                App app = new App();
                app.InitializeComponent();
                app.Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred in Wavemaster:\n{ex.Message}",
                    "Wavemaster - Fatal Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }

    public class App : Application
    {
        // WPFアプリケーションのライフサイクルを管理するためのクラス
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // メインウィンドウのインスタンス生成と表示
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
