using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;

namespace Wavemaster
{
    // Program.cs 自体は Main を持たず、App.xaml (App.xaml.cs) が起動を担当します
    public class ProgramStartup
    {
        public static async Task CheckAndDownloadFFmpegAsync()
        {
            string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
            if (File.Exists(ffmpegPath)) return;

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
                // ダウンロード失敗時はそのまま起動
            }
        }
    }
}
