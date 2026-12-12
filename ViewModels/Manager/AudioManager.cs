using System;
using NAudio.Wave;

namespace GAMENGINE.ViewModels.Manager;

public class AudioManager : IDisposable
{
    private AudioFileReader? _audioFile;
    private WaveOutEvent? _outDevice;
    private bool _isPaused;
    private bool _isDisposed;
    private float _volume;

    public string BackgroundMusicPath { get => _BMpath; set => _BMpath = value; }

    string _BMpath = string.Empty;

    public void AudioInit(float volume = 0.2f, bool autoPlay = false)
    {
        if (_isDisposed || string.IsNullOrWhiteSpace(BackgroundMusicPath)) return;

        DisposeAudio();
        _volume = Math.Clamp(volume, 0f, 1f);

        _audioFile = new AudioFileReader(BackgroundMusicPath) { Volume = _volume };
        _outDevice = new WaveOutEvent();

        _outDevice.Init(_audioFile);
        _outDevice.PlaybackStopped += OnPlaybackStopped;

        if (autoPlay)
        {
            _isPaused = false;
            _outDevice.Play();
        }
        else
        {
            _isPaused = true;
        }
    }

    public void SetVolume(float volume)
    {
        _volume = Math.Clamp(volume, 0f, 1f);
        if (_audioFile != null)
        {
            _audioFile.Volume = _volume;
        }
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
