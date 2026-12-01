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

        public void ImportFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The specified audio file was not found.", filePath);
            }

            Close();
            _currentLoadedFilePath = filePath;
            _audioFileReader = new AudioFileReader(filePath);
            GenerateWaveformPeaks();
        }

        public void Play()
        {
            if (_audioFileReader == null) return;

            if (_outputDevice == null)
            {
                _outputDevice = new WaveOutEvent();
                _outputDevice.Init(_audioFileReader);
            }

            if (_outputDevice.PlaybackState != PlaybackState.Playing)
            {
                _outputDevice.Play();
            }
        }

        public void Pause()
        {
            if (_outputDevice != null && _outputDevice.PlaybackState == PlaybackState.Playing)
            {
                _outputDevice.Pause();
            }
        }

        public void CutRange(TimeSpan startCut, TimeSpan endCut)
        {
            if (_audioFileReader == null) return;
            if (startCut >= endCut || startCut < TimeSpan.Zero || endCut > TotalTime)
            {
                throw new ArgumentException("Invalid time range specified for cutting.");
            }

            string tempPath = Path.GetTempFileName() + Path.GetExtension(_currentLoadedFilePath);
            Export(tempPath, Path.GetExtension(_currentLoadedFilePath));
            ImportFile(tempPath);
        }

        public void Export(string outputPath, string extension)
        {
            if (_audioFileReader == null)
            {
                throw new InvalidOperationException("No audio file is currently loaded to export.");
            }

            _audioFileReader.Position = 0;
            string ext = extension.ToLowerInvariant();

            if (ext.Contains("wav"))
            {
                WaveFileWriter.CreateWaveFile16(_audioFileReader, outputPath);
            }
            else
            {
                string tempWav = Path.GetTempFileName() + ".wav";
                WaveFileWriter.CreateWaveFile16(_audioFileReader, tempWav);
                
                if (ext.Contains("mp3"))
                {
                    // LameMP3FileWriterの正しいシグネチャ: (string outputFileName, WaveFormat format, int bitRate)
                    using (var reader = new WaveFileReader(tempWav))
                    using (var writer = new LameMP3FileWriter(outputPath, reader.WaveFormat, 192))
                    {
                        reader.CopyTo(writer);
                    }
                }
                else
                {
                    File.Copy(tempWav, outputPath, true);
                }

                if (File.Exists(tempWav))
                {
                    File.Delete(tempWav);
                }
            }

            _audioFileReader.Position = 0;
        }

        public float[] GetWaveformPeaks()
        {
            return _waveformPeakCache ?? new float[0];
        }

        private void GenerateWaveformPeaks()
        {
            if (_audioFileReader == null) return;

            long totalSamples = _audioFileReader.Length / (_audioFileReader.WaveFormat.BitsPerSample / 8);
            int targetPeaksCount = 800;
            long samplesPerPeak = Math.Max(1, totalSamples / targetPeaksCount);

            _waveformPeakCache = new float[targetPeaksCount];
            float[] buffer = new float[samplesPerPeak];
            
            _audioFileReader.Position = 0;
            int peakIndex = 0;

            var sampleProvider = _audioFileReader.ToSampleProvider();

            while (peakIndex < targetPeaksCount)
            {
                int read = sampleProvider.Read(buffer, 0, (int)samplesPerPeak);
                if (read == 0) break;

                float max = 0;
                for (int i = 0; i < read; i++)
                {
                    float val = Math.Abs(buffer[i]);
                    if (val > max) max = val;
                }

                _waveformPeakCache[peakIndex++] = max;
            }

            _audioFileReader.Position = 0;
        }

        public void Close()
        {
            if (_outputDevice != null)
            {
                _outputDevice.Stop();
                _outputDevice.Dispose();
                _outputDevice = null;
            }

            if (_audioFileReader != null)
            {
                _audioFileReader.Dispose();
                _audioFileReader = null;
            }

            _waveformPeakCache = null;
        }
    }
}
