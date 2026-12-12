using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using R3;

namespace GAMENGINE.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public Bitmap? ImageBackground { get; } = ImageHelper.LoadFromResource(new System.Uri("avares://GAMENGINE/Assets/Background.png"));
        public Bitmap? ImageWindowRama { get; } = ImageHelper.LoadFromResource(new System.Uri("avares://GAMENGINE/Assets/WindowRama.png"));


        [ObservableProperty] private float _playerHealth = 100f;
        [ObservableProperty] private float _playerMaxHealth = 100f;

        [ObservableProperty] private float _bossHealth = 100f;
        [ObservableProperty] private float _bossMaxHealth = 100f;
        [ObservableProperty] private int _bossPhase = 1;

        [ObservableProperty] private long _score = 0;
        [ObservableProperty] private bool _isPaused = false;

        public MainWindowViewModel() { }

        public void AddScore(float damageDealt, int multiplier = 10)
        {
            Score += (long)(damageDealt * multiplier);
        }

        [RelayCommand]
        public void TogglePause()
        {
            IsPaused = !IsPaused;
        }
    }
}