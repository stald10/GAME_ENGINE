using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using R3;

namespace GAMENGINE.ViewModels;

public enum GameState
{
    StartMenu,
    Playing,
    Paused,
    DieMenu
}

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
    [ObservableProperty] private float _musicVolume = 20f; // в процентах

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsStartMenu))]
    [NotifyPropertyChangedFor(nameof(IsPaused))]
    [NotifyPropertyChangedFor(nameof(IsPlaying))]
    private GameState _currentState = GameState.StartMenu;

    public bool IsStartMenu => CurrentState == GameState.StartMenu;
    public bool IsPaused => CurrentState == GameState.Paused;
    public bool IsPlaying => CurrentState == GameState.Playing;

    [RelayCommand]
    public void StartGame()
    {
        CurrentState = GameState.Playing;
    }

    [RelayCommand]
    public void TogglePause()
    {
        if (CurrentState == GameState.Playing)
            CurrentState = GameState.Paused;
        else if (CurrentState == GameState.Paused)
            CurrentState = GameState.Playing;
    }

    public void AddScore(float damageDealt, int multiplier = 10)
    {
        Score += (long)(damageDealt * multiplier);
    }
}