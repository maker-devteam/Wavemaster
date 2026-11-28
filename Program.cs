using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;

namespace Wavemaster
{
    public static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                // アプリ起動時に FFmpeg の存在チェックを実行
                // （非同期処理を同期的にMainスレッドで安全に待機させる）
                Task.Run(async () => await CheckAndDownloadFFmpegAsync()).GetAwaiter().GetResult();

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

        /// <summary>
        /// ffmpeg.exeが存在するかチェックし、なければ自動ダウンロードを試みるか警告を出す
        /// </summary>
        private static async Task CheckAndDownloadFFmpegAsync()
        {
            string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");

            // すでに存在していれば何もしない（正常）
            if (File.Exists(ffmpegPath))
            {
                return;
            }

            // 見つからない場合の処理
            // ※注意: GitHubの直リンクや、安全なCDNにffmpeg.exeを置くか、
            //       公式のビルド済みzipのURLをここに指定します。
            string ffmpegDownloadUrl = "https://example.com/path/to/ffmpeg.exe"; // ←実際の配布URLに書き換えてください

            try
            {
                // ユーザーに自動ダウンロードするか確認する親切なダイアログを出す
                MessageBoxResult result = MessageBox.Show(
                    "動画のキャプチャに必要な 'ffmpeg.exe' が見つかりません。\n自動でインターネットからダウンロードして修復しますか？",
                    "Wavemaster - コンポーネントの確認",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    using (var client = new HttpClient())
                    {
                        // ダウンロード中のブロックを防ぐため、バイト配列として非同期取得
                        byte[] fileBytes = await client.GetByteArrayAsync(ffmpegDownloadUrl);
                        await File.WriteAllBytesAsync(ffmpegPath, fileBytes);
                    }

                    MessageBox.Show(
                        "ffmpeg.exeのダウンロードが完了しました！",
                        "Wavemaster",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(
                        "ffmpeg.exeがないため、画面の動画キャプチャ（MP4）機能は使用できません（音声録音のみ利用可能となります）。",
                        "Wavemaster",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                // ダウンロードに失敗した場合のエラーハンドリング
                MessageBox.Show(
                    $"ffmpeg.exeの自動ダウンロードに失敗しました: {ex.Message}\n\n手動でffmpeg.exeをアプリのフォルダに配置してください。",
                    "Wavemaster - Warning",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }

    public class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
