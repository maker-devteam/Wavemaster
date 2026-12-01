using System;
using System.IO;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Lame;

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
        SystemAudio
    }

    public class AudioRecorder
    {
        private IWaveIn? _capture;
        private WasapiLoopbackCapture? _loopbackCapture;
        private WaveFileWriter? _writer;
        private LameMP3FileWriter? _mp3Writer;
        
        private string _currentFilePath = string.Empty;
        private AudioFormatType _currentFormat;
        private bool _isRecording = false;

        public bool IsRecording => _isRecording;

        public void StartRecording(string outputPath, AudioFormatType format, AudioSourceType sourceType)
        {
            if (_isRecording) return;

            _currentFilePath = outputPath;
            _currentFormat = format;

            if (sourceType == AudioSourceType.SystemAudio)
            {
                _loopbackCapture = new WasapiLoopbackCapture();
                _loopbackCapture.DataAvailable += OnDataAvailable;
                _loopbackCapture.RecordingStopped += OnRecordingStopped;

                InitializeWriter(_loopbackCapture.WaveFormat, outputPath, format);
                _loopbackCapture.StartRecording();
            }
            else
            {
                var waveIn = new WaveInEvent();
                waveIn.DataAvailable += OnDataAvailable;
                waveIn.RecordingStopped += OnRecordingStopped;

                _capture = waveIn;
                InitializeWriter(waveIn.WaveFormat, outputPath, format);
                waveIn.StartRecording();
            }

            _isRecording = true;
        }

        public void StopRecording()
        {
            if (!_isRecording) return;

            try
            {
                if (_capture is WaveInEvent waveIn)
                {
                    waveIn.StopRecording();
                }
                else if (_loopbackCapture != null)
                {
                    _loopbackCapture.StopRecording();
                }
            }
            catch
            {
                CleanupWriters();
                _isRecording = false;
            }
        }

        private void InitializeWriter(WaveFormat format, string path, AudioFormatType formatType)
        {
            if (formatType == AudioFormatType.WAV)
            {
                _writer = new WaveFileWriter(path, format);
            }
            else if (formatType == AudioFormatType.MP3)
            {
                _mp3Writer = new LameMP3FileWriter(path, format, 192);
            }
            else if (formatType == AudioFormatType.FLAC)
            {
                string tempWav = path + ".tmp.wav";
                _writer = new WaveFileWriter(tempWav, format);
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

            if (_currentFormat == AudioFormatType.FLAC)
            {
                string tempWav = _currentFilePath + ".tmp.wav";
                if (File.Exists(tempWav))
                {
                    if (File.Exists(_currentFilePath)) File.Delete(_currentFilePath);
                    File.Move(tempWav, _currentFilePath);
                }
            }

            _isRecording = false;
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

            if (_capture is WaveInEvent waveIn)
            {
                waveIn.Dispose();
                _capture = null;
            }

            if (_loopbackCapture != null)
            {
                _loopbackCapture.Dispose();
                _loopbackCapture = null;
            }
        }
    }
}
