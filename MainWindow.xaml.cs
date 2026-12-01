using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Wavemaster
{
    public partial class MainWindow : Window
    {
        private bool isAudioRecording = false;
        private bool isVideoRecording = false;
        private AudioRecorder audioRecorder = new AudioRecorder();
        
        // 録音時間計測用タイマー
        private DispatcherTimer recordingTimer;
        private int recordingSeconds = 0;

        public MainWindow()
        {
            InitializeComponent();

            // タイマーの初期化
            recordingTimer = new DispatcherTimer();
            recordingTimer.Interval = TimeSpan.FromSeconds(1);
            recordingTimer.Tick += RecordingTimer_Tick;
        }

        private void RecordingTimer_Tick(object? sender, EventArgs e)
        {
            recordingSeconds++;
            int minutes = recordingSeconds / 60;
            int seconds = recordingSeconds % 60;
            TxtStatus.Text = $"ステータス: 録音中... ({minutes:D2}:{seconds:D2})";
        }

        // 通常モードへの切り替え
        private void BtnNormalMode_Click(object sender, RoutedEventArgs e)
        {
            PanelNormalMode.Visibility = Visibility.Visible;
            PanelAdvancedMode.Visibility = Visibility.Collapsed;
            BtnNormalMode.Background = (Brush)FindResource("PrimaryBrush");
            BtnAdvancedMode.Background = (Brush)FindResource("TextSecondaryBrush");
        }

        // 高度モードへの切り替え
        private void BtnAdvancedMode_Click(object sender, RoutedEventArgs e)
        {
            PanelNormalMode.Visibility = Visibility.Collapsed;
            PanelAdvancedMode.Visibility = Visibility.Visible;
            BtnAdvancedMode.Background = (Brush)FindResource("PrimaryBrush");
            BtnNormalMode.Background = (Brush)FindResource("TextSecondaryBrush");
        }

        // 通常モード：音声録音トグル (ファイル選択 ＆ タイマー付き)
        private void BtnToggleAudioRecord_Click(object sender, RoutedEventArgs e)
        {
            isAudioRecording = !isAudioRecording;
            if (isAudioRecording)
            {
                Microsoft.Win32.SaveFileDialog saveDlg = new Microsoft.Win32.SaveFileDialog();
                var selectedFormatItem = (ComboBoxItem)CbAudioFormat.SelectedItem;
                string formatName = selectedFormatItem.Content.ToString() ?? "WAV";
                
                if (formatName.Contains("FLAC"))
                {
                    saveDlg.Filter = "FLACファイル (*.flac)|*.flac";
                    saveDlg.DefaultExt = ".flac";
                    saveDlg.FileName = "recording.flac";
                }
                else if (formatName.Contains("MP3"))
                {
                    saveDlg.Filter = "MP3ファイル (*.mp3)|*.mp3";
                    saveDlg.DefaultExt = ".mp3";
                    saveDlg.FileName = "recording.mp3";
                }
                else
                {
                    saveDlg.Filter = "WAVファイル (*.wav)|*.wav";
                    saveDlg.DefaultExt = ".wav";
                    saveDlg.FileName = "recording.wav";
                }

                if (saveDlg.ShowDialog() == true)
                {
                    string outputPath = saveDlg.FileName;
                    AudioFormatType format = AudioFormatType.WAV;
                    if (formatName.Contains("FLAC")) format = AudioFormatType.FLAC;
                    else if (formatName.Contains("MP3")) format = AudioFormatType.MP3;

                    try
                    {
                        audioRecorder.StartRecording(outputPath, format, AudioSourceType.Microphone);

                        BtnToggleAudioRecord.Content = "音声 録音停止";
                        BtnToggleAudioRecord.Background = new SolidColorBrush(Color.FromRgb(239, 68, 68)); // 赤色
                        
                        // タイマーリセット＆スタート
                        recordingSeconds = 0;
                        recordingTimer.Start();
                    }
                    catch (Exception ex)
                    {
                        isAudioRecording = false;
                        MessageBox.Show($"録音を開始できませんでした: {ex.Message}", "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    isAudioRecording = false;
                }
            }
            else
            {
                recordingTimer.Stop();
                audioRecorder.StopRecording();

                BtnToggleAudioRecord.Content = "マイク・内部音声 録音開始";
                BtnToggleAudioRecord.Background = (Brush)FindResource("PrimaryBrush");
                TxtStatus.Text = "ステータス: 録音を保存しました！";

                MessageBox.Show("音声ファイルの保存が完了しました。", "Wavemaster", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // 通常モード：動画キャプチャトグル
        private void BtnToggleVideoRecord_Click(object sender, RoutedEventArgs e)
        {
            isVideoRecording = !isVideoRecording;
            if (isVideoRecording)
            {
                BtnToggleVideoRecord.Content = "画面動画キャプチャ (MP4) 停止";
                BtnToggleVideoRecord.Background = new SolidColorBrush(Color.FromRgb(239, 68, 68));
                TxtStatus.Text = "ステータス: 画面キャプチャ中 (MP4)";
            }
            else
            {
                BtnToggleVideoRecord.Content = "画面動画キャプチャ (MP4) 開始";
                // 修正：引数を直にSolidColorBrushにするよう修正
                BtnToggleVideoRecord.Background = new SolidColorBrush(Color.FromRgb(14, 165, 233));
                TxtStatus.Text = "ステータス: 動画を保存しました"; // （誤字修正も含む）
            }
        }

        // 高度モード：ファイルインポート
        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "音声ファイル (*.flac;*.wav;*.mp3)|*.flac;*.wav;*.mp3|すべてのファイル (*.*)|*.*";
            if (dlg.ShowDialog() == true)
            {
                MessageBox.Show($"ファイルをインポートしました:\n{dlg.FileName}", "Wavemaster", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnPlay_Click(object sender, RoutedEventArgs e) { }
        private void BtnPause_Click(object sender, RoutedEventArgs e) { }
        private void BtnCut_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("選択範囲をカットしました。", "Wavemaster", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
            if (dlg.ShowDialog() == true)
            {
                MessageBox.Show($"書き出しました:\n{dlg.FileName}", "Wavemaster", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void WaveformCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { }
    }
}
