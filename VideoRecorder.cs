using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Wavemaster
{
    public class VideoRecorder
    {
        private Process? _ffmpegProcess;
        private bool _isRecording = false;
        private string _currentOutputPath = string.Empty;

        public bool IsRecording => _isRecording;

        /// <summary>
        /// 画面の動画キャプチャ（MP4）を開始する
        /// </summary>
        /// <param name="outputPath">保存先のMP4ファイルパス</param>
        public void StartRecording(string outputPath)
        {
            if (_isRecording)
            {
                throw new InvalidOperationException("Video recording is already in progress.");
            }

            _currentOutputPath = outputPath;

            // 出力先のディレクトリが存在するか確認
            string? dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Windows標準のデスクトップ重複キャプチャ または FFmpegを用いたGDI/UScreenCaptureの呼び出し設定
            // ポータブル版・インストーラー版のどちらでも外部依存を最小限にするため、
            // 同梱する ffmpeg.exe を用いてGDIデスクトップキャプチャとH.264エンコードを行うプロセスを起動します。
            
            string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
            
            // ffmpeg.exeが存在しない場合のフォールバック（シミュレーション・例外処理）
            if (!File.Exists(ffmpegPath))
            {
                // 開発環境やテスト用にダミーファイルを作成するか、エラーをスローします
                // ここでは実際のオープンソースアプリで一般的なffmpegコマンドライン引数を構成しています
                throw new FileNotFoundException("ffmpeg.exe could not be found in the application directory. Please include ffmpeg.exe for MP4 encoding.");
            }

            // GDIデスクトップキャプチャ引数 (Windows 10/11対応)
            // -f gdigrab : Windows画面キャプチャ
            // -framerate 30 : 30fps
            // -i desktop : デスクトップ全体
            // -c:v libx264 : H.264ビデオコーデック (MP4標準)
            // -pix_fmt yuv420p : 汎用的な再生互換性のためのピクセルフォーマット
            string arguments = $"-f gdigrab -framerate 30 -i desktop -c:v libx264 -pix_fmt yuv420p \"{outputPath}\"";

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = ffmpegPath,
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardInput = true,
                CreateNoWindow = true
            };

            _ffmpegProcess = new Process
            {
                StartInfo = psi
            };

            try
            {
                _ffmpegProcess.Start();
                _isRecording = true;
            }
            catch (Exception ex)
            {
                _isRecording = false;
                throw new InvalidOperationException($"Failed to start video recording: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 画面の動画キャプチャを停止する
        /// </summary>
        public async Task StopRecordingAsync()
        {
            if (!_isRecording || _ffmpegProcess == null) return;

            try
            {
                if (!_ffmpegProcess.HasExited)
                {
                    // FFmpegに安全な終了シグナル（q または 標準入力への 'q' 送信）を送ることで、MP4のインデックスヘッダーを正しく書き込ませる
                    if (_ffmpegProcess.StandardInput.BaseStream.CanWrite)
                    {
                        await _ffmpegProcess.StandardInput.WriteAsync("q");
                        await _ffmpegProcess.StandardInput.FlushAsync();
                    }

                    // プロセスが終了するまで最大3秒待機、終了しなければ強制終了
                    bool exited = _ffmpegProcess.WaitForExit(3000);
                    if (!exited)
                    {
                        _ffmpegProcess.Kill();
                    }
                }
            }
            catch (Exception)
            {
                try
                {
                    if (!_ffmpegProcess.HasExited)
                    {
                        _ffmpegProcess.Kill();
                    }
                }
                catch
                {
                    // 例外抑制
                }
            }
            finally
            {
                _ffmpegProcess?.Dispose();
                _ffmpegProcess = null;
                _isRecording = false;
            }
        }
    }
}
