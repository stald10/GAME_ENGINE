using System;
using System.Threading;
using LibVLCSharp.Shared;

namespace GAMENGINE.ViewModels.Manager;

public class AudioManager : IDisposable
{
    private Media? _media;
    private LibVLC? _libVLC;
    private MediaPlayer? _mediaPlayer;
    private bool _isPaused;
    private bool _isDisposed;
    private float _volume;

    public string BackgroundMusicPath { get => _BMpath; set => _BMpath = value; }

    string _BMpath = string.Empty;

    public void AudioInit(float volume = 0.2f, bool autoPlay = false)
    {
        if (_isDisposed || string.IsNullOrWhiteSpace(BackgroundMusicPath)) return;

        if (_libVLC is not null ) DisposeAudio();
        _volume = Math.Clamp(volume, 0f, 1f);

        Core.Initialize();

        _libVLC = new LibVLC();

        _media = new Media(_libVLC, BackgroundMusicPath, FromType.FromPath);
        _mediaPlayer = new MediaPlayer(_media);

        _mediaPlayer.EndReached += OnEndReached;

        if (autoPlay)
        {
            _isPaused = false;
            _mediaPlayer.Play();
            SetVolume(_volume);
        }
        else
        {
            _isPaused = true;
        }
    }

    public void SetVolume(float volume)
    {
        _volume = Math.Clamp(volume, 0f, 1f);
        if (_mediaPlayer != null)
        {
            _mediaPlayer.Volume = (int)Math.Round(_volume*100);
        }
    }

    private void OnEndReached(object? sender, EventArgs e)
    {
        if (_isPaused || _isDisposed ||  _mediaPlayer == null || _media == null)
            return;


        ThreadPool.QueueUserWorkItem(_ => {
            if (!_isDisposed && !_isPaused && _mediaPlayer != null && _media != null) 
            {
                _mediaPlayer.Play(_media);
                SetVolume(_volume);
            }
        });

    }

    public void Pause()
    {
        if (_isPaused || _mediaPlayer == null) return;

        _isPaused = true;
        _mediaPlayer.Pause();
    }

    public void Restart()
    {
        if (_isDisposed || _mediaPlayer == null) return;

        _isPaused = false;
        _mediaPlayer.Stop();
        _mediaPlayer.Play();
        SetVolume(_volume);
    }

    public void StopAndReset()
    {
        if (_isDisposed || _mediaPlayer == null) return;

        _isPaused = true;
        _mediaPlayer.Stop();
    }

    public void Resume()
    {
        if (!_isPaused || _mediaPlayer == null) return;

        _isPaused = false;
        _mediaPlayer.Play();
        SetVolume(_volume);
    }

    private void DisposeAudio()
    {
        if (_mediaPlayer != null)
        {
            _mediaPlayer.EndReached -= OnEndReached;
            _mediaPlayer.Stop();
            _mediaPlayer.Dispose();
            _mediaPlayer = null;
        }

        _media?.Dispose();
        _media = null;

        _libVLC?.Dispose();
        _libVLC = null;
    }

    public void Dispose()
    {
        if (_isDisposed) return;

        _isDisposed = true;
        DisposeAudio();
    }

}
