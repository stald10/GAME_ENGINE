using System;
using NAudio.Wave;

namespace GAMENGINE.ViewModels.Manager
{
    public class AudioManager : IDisposable
    {
        private AudioFileReader? _audioFile;
        private WaveOutEvent? _outDevice;
        private bool _isPaused;
        private bool _isDisposed;

        public string BackgroundMusicPath { get => _BMpath; set => _BMpath = value; }

        string _BMpath = string.Empty;

        public void AudioInit(float volume = 0.2f) 
        {
            if (_isDisposed || string.IsNullOrWhiteSpace(BackgroundMusicPath)) return;

            DisposeAudio();
            _isPaused = false;

            _audioFile = new AudioFileReader(BackgroundMusicPath) { Volume = volume };
            _outDevice = new WaveOutEvent();

            _outDevice.Init(_audioFile);
            _outDevice.PlaybackStopped += OnPlaybackStopped;
            _outDevice.Play();
        }
        private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
        {
            if (_isPaused || _isDisposed || e.Exception != null || _audioFile == null || _outDevice == null)
                return;

            _audioFile.Position = 0;
            _outDevice.Play();
        }

        public void Pause()
        {
            if (_isPaused || _outDevice == null) return;

            _isPaused = true;
            _outDevice.Pause();
        }

        public void Resume()
        {
            if (!_isPaused || _outDevice == null) return;

            _isPaused = false;
            _outDevice.Play();
        }

        private void DisposeAudio()
        {
            if (_outDevice != null)
            {
                _outDevice.PlaybackStopped -= OnPlaybackStopped;
                _outDevice.Stop();
                _outDevice.Dispose();
                _outDevice = null;
            }

            _audioFile?.Dispose();
            _audioFile = null;
        }

        public void Dispose()
        {
            if (_isDisposed) return;

            _isDisposed = true;
            DisposeAudio();
        }

    }
}
