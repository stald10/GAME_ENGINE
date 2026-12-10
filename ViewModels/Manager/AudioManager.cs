using System;
using NAudio.Wave;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Manager
{
    public class AudioManager
    {
        private AudioFileReader? _audioFile;
        private WaveOutEvent? _outDevice;
        public string BackgroundMusicPath { get => _BMpath; set => _BMpath = value; }

        string _BMpath = string.Empty;

        public void AudioInit(float volume = 0.4f) 
        {
            _outDevice?.Stop();
            _outDevice?.Dispose();
            _audioFile?.Dispose();

            _audioFile = new AudioFileReader(_BMpath) { Volume = volume };
            _outDevice = new WaveOutEvent();

            _outDevice.Init(_audioFile);
            _outDevice.PlaybackStopped += (s, e) => { _audioFile.Position = 0; _outDevice.Play(); };
            _outDevice.Play();


        }


    }
}
