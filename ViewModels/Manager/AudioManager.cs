using Avalonia.Platform;
using LibVLCSharp.Shared;
using System;
using System.IO;
using System.Threading;

namespace GAMENGINE.ViewModels.Manager;

public class AudioManager : IDisposable
{
    private Media? _media;
    private StreamMediaInput? _mediaInput;
    private MemoryStream? _audioStream;
    private LibVLC? _libVLC;
    private MediaPlayer? _mediaPlayer;
    private bool _isPaused;
    private bool _isDisposed;
    private float _volume;

    public Uri BackgroundMusicUri { get; set; }

    string _BMpath = string.Empty;

    public void AudioInit(float volume = 0.2f, bool autoPlay = false)
    {
        if (_isDisposed || BackgroundMusicUri == null) return;

        if (_libVLC is not null ) DisposeAudio();
        _volume = Math.Clamp(volume, 0f, 1f);

        Core.Initialize();

        _libVLC = new LibVLC();

        using Stream assetStream = AssetLoader.Open(BackgroundMusicUri);
        _audioStream = new MemoryStream();
        assetStream.CopyTo(_audioStream);
        _audioStream.Position = 0;

        _mediaInput = new StreamMediaInput(_audioStream);
        _media = new Media(_libVLC, _mediaInput);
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
                if (_audioStream != null)
                {
                    _audioStream.Position = 0;
                }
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
        if (_audioStream != null)
        {
            _audioStream.Position = 0;
        }
        _mediaPlayer.Play();
        SetVolume(_volume);
    }

    public void StopAndReset()
    {
        if (_isDisposed || _mediaPlayer == null) return;

        _isPaused = true;
        _mediaPlayer.Stop();
        if (_audioStream != null)
        {
            _audioStream.Position = 0;
        }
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

        _mediaInput?.Dispose();
        _mediaInput = null;

        _audioStream?.Dispose();
        _audioStream = null;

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
