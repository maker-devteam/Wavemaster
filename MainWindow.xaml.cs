using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Wavemaster
{
    public partial class MainWindow : Window
    {
        private bool isAudioRecording = false;
        private bool isVideoRecording = false;

        public MainWindow()
        {
            InitializeComponent();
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

        // 通常モード：音声録音トグル
        private void BtnToggleAudioRecord_Click(object sender, RoutedEventArgs e)
        {
            isAudioRecording = !isAudioRecording;
            if (isAudioRecording)
            {
                var selectedFormat = ((ComboBoxItem)CbAudioFormat.SelectedItem).Content.ToString();
                BtnToggleAudioRecord.Content = "音声 録音停止";
                BtnToggleAudioRecord.Background = new SolidColorBrush(Color.FromRgb(239, 68, 68)); // 赤色
                TxtStatus.Text = $"ステータス: 音声録音中 ({selectedFormat})";
            }
            else
            {
                BtnToggleAudioRecord.Content = "マイク・内部音声 録音開始";
                BtnToggleAudioRecord.Background = (Brush)FindResource("PrimaryBrush");
                TxtStatus.Text = "ステータス: 録音を保存しました";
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
                BtnToggleVideoRecord.Background = new SolidColorBrush(Color.FromRgb(14, 165, 233));
                TxtStatus.Text = "ステータス: 動画を保存しました";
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

        // 高度モード：再生
        private void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            // 音声再生ロジックの呼び出しプレースホルダー
        }

        // 高度モード：一時停止
        private void BtnPause_Click(object sender, RoutedEventArgs e)
        {
            // 音声一時停止ロジックの呼び出しプレースホルダー
        }

        // 高度モード：カット
        private void BtnCut_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("選択範囲をカットしました。", "Wavemaster", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // 高度モード：エクスポート
        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "FLACファイル (*.flac)|*.flac|WAVファイル (*.wav)|*.wav|MP3ファイル (*.mp3)|*.mp3";
            if (dlg.ShowDialog() == true)
            {
                MessageBox.Show($"ファイルを書き出しました:\n{dlg.FileName}", "Wavemaster", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // 波形キャンバス操作
        private void WaveformCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Point position = e.GetPosition(WaveformCanvas);
            // 波形のシーク位置変更や選択範囲指定処理
        }
    }
}
