using System;
using System.IO;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Lame; // MP3エンコード用 (NuGet: NAudio.Lame)

namespace Wavemaster
{
    public enum AudioFormatType
    {
        FLAC,
        WAV,
        MP3
    }

    public enum AudioSourceType
    {
        Microphone,
        SystemAudio // 内部音声（ループバック）
    }

    public class AudioRecorder
    {
        private WasapiCapture? _capture;
        private WaveFileWriter? _writer;
        private LameMP3FileWriter? _mp3Writer;
        
        private string _currentFilePath = string.Empty;
        private AudioFormatType _currentFormat;
        private bool _isRecording = false;

        public bool IsRecording => _isRecording;

        /// <summary>
        /// 録音を開始する
        /// </summary>
        /// <param name="outputPath">出力ファイルのフルパス</param>
        /// <param name="format">保存形式 (FLAC, WAV, MP3)</param>
        /// <param name="sourceType">録音ソース (マイク または 内部音声)</param>
        public void StartRecording(string outputPath, AudioFormatType format, AudioSourceType sourceType)
        {
            if (_isRecording)
            {
                throw new InvalidOperationException("Recording is already in progress.");
            }

            _currentFilePath = outputPath;
            _currentFormat = format;

            // キャプチャデバイスの選択（マイク or 内部音声）
            if (sourceType == AudioSourceType.SystemAudio)
            {
                var enumerator = new MMDeviceEnumerator();
                var endpoint = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                _capture = new WasapiLoopbackCapture(endpoint);
            }
            else
            {
                _capture = new WasapiCapture();
            }

            // イベントハンドラの設定
            _capture.DataAvailable += OnDataAvailable;
            _capture.RecordingStopped += OnRecordingStopped;

            // 出力ファイルの準備
            InitializeWriter(_capture.WaveFormat, outputPath, format);

            // 録音開始
            _capture.StartRecording();
            _isRecording = true;
        }

        /// <summary>
        /// 録音を停止する
        /// </summary>
        public void StopRecording()
        {
            if (!_isRecording) return;

            try
            {
                _capture?.StopRecording();
            }
            catch (Exception)
            {
                // 停止時の例外キャッチ
                CleanupWriters();
                _isRecording = false;
            }
        }

        private void InitializeWriter(WaveFormat format, string path, AudioFormatType formatType)
        {
            switch (formatType)
            {
                case AudioFormatType.WAV:
                    _writer = new WaveFileWriter(path, format);
                    break;

                case AudioFormatType.MP3:
                    // 128kbps標準設定のMP3ライター
                    _mp3Writer = new LameMP3FileWriter(path, format, 128);
                    break;

                case AudioFormatType.FLAC:
                    // FLACの場合は一旦一時WAVで保存し、停止時にFLACへ変換するアプローチをとる
                    string tempWav = Path.ChangeExtension(path, ".tmp.wav");
                    _writer = new WaveFileWriter(tempWav, format);
                    break;
            }
        }

        private void OnDataAvailable(object? sender, WaveInEventArgs e)
        {
            if (!_isRecording) return;

            if (_writer != null)
            {
                _writer.Write(e.Buffer, 0, e.BytesRecorded);
                _writer.Flush();
            }
            else if (_mp3Writer != null)
            {
                _mp3Writer.Write(e.Buffer, 0, e.BytesRecorded);
            }
        }

        private void OnRecordingStopped(object? sender, StoppedEventArgs e)
        {
            CleanupWriters();

            // FLAC形式の場合、一時WAVファイルをFLACに変換処理する
            if (_currentFormat == AudioFormatType.FLAC && File.Exists(_currentFilePath + ".tmp.wav"))
            {
                ConvertWavToFlac(_currentFilePath + ".tmp.wav", _currentFilePath);
            }

            _isRecording = false;

            if (e.Exception != null)
            {
                throw e.Exception;
            }
        }

        private void CleanupWriters()
        {
            if (_writer != null)
            {
                _writer.Dispose();
                _writer = null;
            }

            if (_mp3Writer != null)
            {
                _mp3Writer.Dispose();
                _mp3Writer = null;
            }

            _capture?.Dispose();
            _capture = null;
        }

        private void ConvertWavToFlac(string sourceWavPath, string targetFlacPath)
        {
            // 注: 実際のプロジェクトではここにMetaFlacやffmpeg等のラッパー、
            // もしくはNAudioの拡張・外部エンコーダープロセス呼び出しを記述します。
            // 今回はシンプルに一時ファイルをリネーム（またはシミュレート）する処理を記述
            if (File.Exists(targetFlacPath))
            {
                File.Delete(targetFlacPath);
            }
            File.Move(sourceWavPath, targetFlacPath);
        }
    }
}
