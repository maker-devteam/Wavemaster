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
                Task.Run(async () => await CheckAndDownloadFFmpegAsync()).GetAwaiter().GetResult();

                Application app = new Application();
                MainWindow mainWindow = new MainWindow();
                app.Run(mainWindow);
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

        private static async Task CheckAndDownloadFFmpegAsync()
        {
            string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
            if (File.Exists(ffmpegPath)) return;

            // プレースホルダー（必要に応じて実際のURLに書き換えてください）
            string ffmpegDownloadUrl = "https://example.com/ffmpeg.exe";

            try
            {
                MessageBoxResult result = MessageBox.Show(
                    "動画のキャプチャに必要な 'ffmpeg.exe' が見つかりません。\n自動でインターネットからダウンロードして修復しますか？",
                    "Wavemaster - コンポーネントの確認",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    using (var client = new HttpClient())
                    {
                        byte[] fileBytes = await client.GetByteArrayAsync(ffmpegDownloadUrl);
                        await File.WriteAllBytesAsync(ffmpegPath, fileBytes);
                    }
                }
            }
            catch
            {
                // ダウンロード失敗時はスルーして起動継続
            }
        }
    }
}
