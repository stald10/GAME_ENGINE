using System;
using Avalonia.Media.Imaging;
using R3;

namespace GAMENGINE.ViewModels
{
    public enum GameState
    {
        StartMenu,
        Playing,
        Paused,
        Victory,
        GameOver
    }

    public class MainWindowViewModel : ViewModelBase
    {
        public Bitmap? ImageBackground { get; } = ImageHelper.LoadFromResource(new Uri("avares://GAMENGINE/Assets/Background.png"));
        public Bitmap? ImageWindowRama { get; } = ImageHelper.LoadFromResource(new Uri("avares://GAMENGINE/Assets/WindowRama.png"));

        public BindableReactiveProperty<float> PlayerHealth { get; } = new(100f);
        public BindableReactiveProperty<float> PlayerMaxHealth { get; } = new(100f);

        public BindableReactiveProperty<float> BossHealth { get; } = new(100f);
        public BindableReactiveProperty<float> BossMaxHealth { get; } = new(100f);
        public BindableReactiveProperty<int> BossPhase { get; } = new(1);

        public BindableReactiveProperty<long> Score { get; } = new(0);
        public BindableReactiveProperty<float> MusicVolume { get; } = new(20f);
        public BindableReactiveProperty<GameState> CurrentState { get; } = new(GameState.StartMenu);

        public BindableReactiveProperty<bool> IsStartMenu { get; } = new(true);
        public BindableReactiveProperty<bool> IsPaused { get; } = new(false);
        public BindableReactiveProperty<bool> IsPlaying { get; } = new(false);
        public BindableReactiveProperty<bool> IsVictory { get; } = new(false);
        public BindableReactiveProperty<bool> IsGameOver { get; } = new(false);

        public Subject<Unit> RestartRequested { get; } = new();

        public ReactiveCommand<Unit> StartGameCommand { get; } = new();
        public ReactiveCommand<Unit> TogglePauseCommand { get; } = new();
        public ReactiveCommand<Unit> RestartGameCommand { get; } = new();
        public ReactiveCommand<Unit> ReturnToMenuCommand { get; } = new();

        public MainWindowViewModel()
        {
            CurrentState.Subscribe(state =>
            {
                IsStartMenu.Value = state == GameState.StartMenu;
                IsPaused.Value = state == GameState.Paused;
                IsPlaying.Value = state == GameState.Playing;
                IsVictory.Value = state == GameState.Victory;
                IsGameOver.Value = state == GameState.GameOver;
            }).AddTo(Disposables);

            StartGameCommand.Subscribe(_ => CurrentState.Value = GameState.Playing).AddTo(Disposables);
            TogglePauseCommand.Subscribe(_ => TogglePause()).AddTo(Disposables);
            RestartGameCommand.Subscribe(_ =>
            {
                Score.Value = 0;
                RestartRequested.OnNext(Unit.Default);
                CurrentState.Value = GameState.Playing;
            }).AddTo(Disposables);

            ReturnToMenuCommand.Subscribe(_ =>
            {
                Score.Value = 0;
                RestartRequested.OnNext(Unit.Default);
                CurrentState.Value = GameState.StartMenu;
            }).AddTo(Disposables);
        }

        public void TogglePause()
        {
            if (CurrentState.Value == GameState.Playing)
                CurrentState.Value = GameState.Paused;
            else if (CurrentState.Value == GameState.Paused)
                CurrentState.Value = GameState.Playing;
        }

        public void AddScore(float damageDealt, int multiplier = 10)
        {
            Score.Value += (long)(damageDealt * multiplier);
        }
    }
}
