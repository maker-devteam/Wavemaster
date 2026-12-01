using System;
using System.IO;
using NAudio.Wave;
using NAudio.Lame;

namespace Wavemaster
{
    public class AudioEditor
    {
        private AudioFileReader? _audioFileReader;
        private WaveOutEvent? _outputDevice;
        private string _currentLoadedFilePath = string.Empty;
        private float[]? _waveformPeakCache;
        
        public bool IsLoaded => _audioFileReader != null;
        public TimeSpan TotalTime => _audioFileReader?.TotalTime ?? TimeSpan.Zero;
        public TimeSpan CurrentTime 
        {
            get => _audioFileReader?.CurrentTime ?? TimeSpan.Zero;
            set
            {
                if (_audioFileReader != null)
                {
                    if (value < TimeSpan.Zero) _audioFileReader.CurrentTime = TimeSpan.Zero;
                    else if (value > _audioFileReader.TotalTime) _audioFileReader.CurrentTime = _audioFileReader.TotalTime;
                    else _audioFileReader.CurrentTime = value;
                }
            }
        }

        public void Im
