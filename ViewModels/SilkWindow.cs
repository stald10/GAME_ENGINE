using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Avalonia.Threading;
using GAMENGINE.Models.PhysModel;
using GAMENGINE.Models.State.BossPhase;
using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.ViewModels.Manager;
using GAMENGINE.ViewModels.Object.Prefabs;
using GAMENGINE.Models.State.BossPhase;
using Silk.NET.Direct3D11;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using R3;

namespace GAMENGINE.ViewModels;

public class SilkWindow : OpenGlControlBase
{
    private static readonly Uri BaseUri = new("avares://GAMENGINE/Assets/");

    private MainWindowViewModel? _vm;
    private readonly CompositeDisposable _disposables = new();
    private GL? Gl;
    private Graphics.Shader Shader;
    private Texture2D Texture;
    private Player Player;
    private Enemy Boss;
    private SpriteRender Renderer;
    private BulletManager _bulletManager;
    private BulletManager _bulletManagerPlayer;
    private AnimatorManager _bossAnimationSequence;
    private AudioManager _audioManager;


    private readonly Stopwatch _stopwatch = new();
    private double _lastTime = 0;
    private double _accumulator = 0;
    private double FixedDeltaTime = 1.0f / 60.0f;

    private readonly HashSet<PhysicalKey> _pressedKeys = new();

    private  double Scaling;
    
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        TryBindViewModel();

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel != null)
        {
            topLevel.KeyUp += (s, args) => _pressedKeys.Remove(args.PhysicalKey);
            topLevel.KeyDown += (s, args) =>
            {
                if (args.PhysicalKey == PhysicalKey.Escape)
                {
                    _vm?.TogglePause();
                    _pressedKeys.Clear();
                    return;
                }

                if (_vm?.IsPlaying.Value == true)
                {
                    _pressedKeys.Add(args.PhysicalKey);
                }
            };
        }
    }

    private static readonly string VertexShaderSource = @"
        #version 330 core
        layout (location = 0) in vec4 vertex; // <vec2 position, vec2 texCoords>
        
        out vec2 TexCoords;
        
        uniform mat4 model;
        uniform mat4 projection;
        
        void main()
        {
            TexCoords = vertex.zw;
            gl_Position = projection * model * vec4(vertex.xy, 0.0, 1.0);
        }
        ";

    
    private static readonly string FragmentShaderSource = @"
        #version 330 core
        in vec2 TexCoords;
        out vec4 color;
        
        uniform sampler2D image;
        uniform vec3 spriteColor;
        
        void main()
        {    
            color = vec4(spriteColor, 1.0) * texture(image, TexCoords);
        }  
        ";

    private static readonly float[] Vertices =
    {
        //X    Y      Z
         0.5f,  0.5f, 0.0f,
         0.5f, -0.5f, 0.0f,
        -0.5f, -0.5f, 0.0f,
        -0.5f,  0.5f, 0.5f
    };

    private static readonly uint[] Indices =
    {
        0, 1, 3,
        1, 2, 3
    };

    protected override void OnOpenGlInit(GlInterface gl)
    {



        base.OnOpenGlInit(gl);
        Gl = GL.GetApi(gl.GetProcAddress);

        Shader = ResourceManager.LoadShader(
    new Uri(BaseUri, "Shader/VertexShaderSource.vert"),
    new Uri(BaseUri, "Shader/FragmentShaderSource.frag"),
    null,
    "sprite",
    Gl);

        ResourceManager.GetShader("sprite").Use().SetInteger("image", 0);

        Scaling = TopLevel.GetTopLevel(this)!.RenderScaling;

        float W = (float)(Bounds.Width * Scaling);
        float H = (float)(Bounds.Height * Scaling);

    Matrix4X4<float> projection = Matrix4X4.CreateOrthographicOffCenter(
            0.0f, 
            W, 
            H, 
            0.0f, 
            -1.0f, 
            1.0f
            );

        ResourceManager.GetShader("sprite").Use().SetMatrix4("projection", projection);


        Renderer = new SpriteRender(ResourceManager.GetShader("sprite"), Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Characters/Player.png"), true, "face", Gl);


        #region Bullets
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Bullets/SmallCircleOutlined.png"), true, "bullet1", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Bullets/SmallCircle.png"), true, "bullet2", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Bullets/ArrowHead.png"), true, "bullet3", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Bullets/BigCircle.png"), true, "bullet4", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Bullets/LongBullet.png"), true, "bullet5", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Bullets/bulletP1.png"), true, "bullet6", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Bullets/bulletB3.png"), true, "bullet7", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Bullets/bulletB5.png"), true, "bullet8", Gl);
        #endregion

        #region IdleBossAnimation
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossIdle1.png"), true, "BossIdle1", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossIdle2.png"), true, "BossIdle2", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossIdle3.png"), true, "BossIdle3", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossIdle4.png"), true, "BossIdle4", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossIdle5.png"), true, "BossIdle5", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossIdle6.png"), true, "BossIdle6", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossIdle7.png"), true, "BossIdle7", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossIdle8.png"), true, "BossIdle8", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossIdle9.png"), true, "BossIdle9", Gl);
        #endregion

        #region MoveLeftBossAnimation
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossMoveLeft1.png"), true, "BossMoveLeft1", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossMoveLeft2.png"), true, "BossMoveLeft2", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossMoveLeft3.png"), true, "BossMoveLeft3", Gl);
        #endregion

        #region MoveRightBossAnimation
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossMoveRight1.png"), true, "BossMoveRight1", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossMoveRight2.png"), true, "BossMoveRight2", Gl);
        Texture = ResourceManager.LoadTexture(new Uri(BaseUri, "Texture/Boss/BossMoveRight3.png"), true, "BossMoveRight3", Gl);
        #endregion

        Boss = new(Gl)
        {
            Sprite = ResourceManager.GetTexture("BossIdle1"),
            Position = new Vector2D<float>(W / 2f - 45f, H / 2f - 50f),
            Size = new Vector2D<float>(112f, 112f),
            Rotation = 0f,
            IsSolid = true
        };

        var bossConfig = JSONReader<BossConfig>.LoadFromUri(new Uri(BaseUri, "System/boss_stage1.json"));
        var playerConfig = JSONReader<PlayerConfig>.LoadFromUri(new Uri(BaseUri, "System/player_power_up.json"));
        Boss.LoadConfig(bossConfig!);



        _bossAnimationSequence = new AnimatorManager
        {
            sequence = new() { {AnimatorManager.State.Idle, 
                                new [] {ResourceManager.GetTexture("BossIdle1"),
                                        ResourceManager.GetTexture("BossIdle2"),
                                        ResourceManager.GetTexture("BossIdle3"),
                                        ResourceManager.GetTexture("BossIdle4"),
                                        ResourceManager.GetTexture("BossIdle5"),
                                        ResourceManager.GetTexture("BossIdle6"),
                                        ResourceManager.GetTexture("BossIdle7"),
                                        ResourceManager.GetTexture("BossIdle8"),
                                        ResourceManager.GetTexture("BossIdle9")
                                        }
                                },
                               {AnimatorManager.State.MoveLeft, 
                                new[] {ResourceManager.GetTexture("BossMoveLeft1"),
                                       ResourceManager.GetTexture("BossMoveLeft2"),
                                       ResourceManager.GetTexture("BossMoveLeft3")
                                       } 
                                },
                               {AnimatorManager.State.MoveRight, 
                                new[] {ResourceManager.GetTexture("BossMoveRight1"),
                                       ResourceManager.GetTexture("BossMoveRight2"),
                                       ResourceManager.GetTexture("BossMoveRight3")
                                       } 
                                }

            },
            entity = Boss
        };

        Player = new(Gl)
        {
            Speed = 300f,
            Sprite = ResourceManager.GetTexture("face"),
            Position = new Vector2D<float>(400.0f, 200.0f),
            Size = new Vector2D<float>(60.25f, 60.75f),
            Rotation = 0f,
            IsSolid = true
        };

        Player.LoadConfig(playerConfig);


        _bulletManager = new BulletManager
        {
            Sprite = ResourceManager.GetTexture("bullet1"), 
            Offset = new Vector2D<float>(W / 2f, H / 2f)
        };

        _bulletManagerPlayer = new BulletManager
        {
            PatternArrays = 1,
            BulletsPerArray = 1,
            ArrayAngle = 0,
            SpinRate = 0,
            SpinModificator = 0,
            BulletAcceleration = 0,
            BulletCurve = 0f,
            Sprite = ResourceManager.GetTexture("bullet1"),
            Offset = new Vector2D<float>(Player.Position.X + Player.Size.X/2, Player.Position.Y + Player.Size.Y / 2),
            DefaultAngle = 90,
            ObjectHeight = 0,
            ObjectWidth = 0,
            FireRate = 5
        };

        _audioManager = new AudioManager
        {
            BackgroundMusicUri = new Uri(BaseUri, "Sound/SURVIVAL MODE...mp3")
        };
        _audioManager.AudioInit(_vm != null ? _vm.MusicVolume.Value / 100f : 0.2f, autoPlay: false);

        TryBindViewModel();

        _stopwatch.Start();
        _lastTime = _stopwatch.Elapsed.TotalSeconds;
    }

    protected override void OnOpenGlDeinit(GlInterface gl)
    {
        _disposables.Dispose();
        _audioManager?.Dispose();
        Renderer.Dispose();
        ResourceManager.Clear(Gl!);
        base.OnOpenGlDeinit(gl);
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        _vm = DataContext as MainWindowViewModel;
        TryBindViewModel();
    }

    private void TryBindViewModel()
    {
        if (_vm == null || Player == null || Boss == null) return;

        _disposables.Clear();

        Player.Health.Subscribe(hp =>
        {
            _vm.PlayerHealth.Value = hp;
            if (hp <= 0 && _vm.IsPlaying.Value)
            {
                _pressedKeys.Clear();
                _vm.CurrentState.Value = GameState.GameOver;
            }
        }).AddTo(_disposables);

        Boss.Health.Subscribe(hp =>
        {
            _vm.BossHealth.Value = hp;
            if (hp <= 0 && _vm.IsPlaying.Value)
            {
                _pressedKeys.Clear();
                _vm.CurrentState.Value = GameState.Victory;
            }
        }).AddTo(_disposables);

        Boss.MaxHealth.Subscribe(maxHp => _vm.BossMaxHealth.Value = maxHp).AddTo(_disposables);
        Boss.CurrentPhase.Subscribe(phase => _vm.BossPhase.Value = phase + 1).AddTo(_disposables);

        _vm.CurrentState.Subscribe(state =>
        {
            if (state == GameState.Playing) _audioManager?.Resume();
            else _audioManager?.Pause();
        }).AddTo(_disposables);

        _vm.MusicVolume.Subscribe(vol => _audioManager?.SetVolume(vol / 100f)).AddTo(_disposables);

        _vm.RestartRequested.Subscribe(_ => ResetWorld()).AddTo(_disposables);
    }

    private void ResetWorld()
    {
        _pressedKeys.Clear();
        _accumulator = 0;

        _bulletManager.bulletArray.Clear();
        _bulletManager.StartAngle = 0f;

        _bulletManagerPlayer.bulletArray.Clear();
        _bulletManagerPlayer.StartAngle = 0f;

        Player.Reset(new Vector2D<float>(400.0f, 200.0f));
        Boss.Reset(new Vector2D<float>((float)(Bounds.Width* Scaling) / 2f - 45f, (float)(Bounds.Height* Scaling) / 2f - 50f));
        _bossAnimationSequence.SetState(AnimatorManager.State.Idle);

        _audioManager?.StopAndReset();
    }

    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (_vm == null) return;

        if (e.PropertyName == nameof(MainWindowViewModel.CurrentState) && _vm != null)
        {
            if (_vm?.IsPlaying.CurrentValue == true) _audioManager?.Resume();
            else _audioManager?.Pause();
        }
        else if (e.PropertyName == nameof(MainWindowViewModel.MusicVolume))
        {
            _audioManager?.SetVolume(_vm!.MusicVolume.Value / 100f);
        }
    }

    protected override void OnOpenGlRender(GlInterface gl, int fb)
    {
        Gl.ClearColor(Color.OrangeRed);
        Gl.Clear((uint)(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit));
        Gl.Disable(EnableCap.DepthTest);

        Gl.Enable(EnableCap.Blend);
        Gl.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);

        float Ww = (float)(Bounds.Width * Scaling);
        float Hh = (float)(Bounds.Height * Scaling);


        Gl.Viewport(0, 0, (uint)Ww, (uint)Hh);



        //Matrix4X4<float> projection = Matrix4X4.CreateOrthographicOffCenter(
        //        0.0f,
        //        Ww,
        //        Hh,
        //        0.0f,
        //        -1.0f,
        //        1.0f
        //        );

        //ResourceManager.GetShader("sprite").Use().SetMatrix4("projection", projection);



        double currentTime = _stopwatch.Elapsed.TotalSeconds;
        double frameTime = currentTime - _lastTime;
        _lastTime = currentTime;

        if (_vm?.IsPlaying.CurrentValue != true)
        {
            _accumulator = 0;
        }
        else
        {
            if (frameTime > 0.25) frameTime = 0.25;
            _accumulator += frameTime;

            while (_accumulator >= FixedDeltaTime)
            {
                _bulletManagerPlayer.IsFiltr = false;
                _bulletManagerPlayer.Offset = new Vector2D<float>(Player.Position.X + Player.Size.X / 2, Player.Position.Y + Player.Size.Y / 2);


                bool isShift = _pressedKeys.Contains(PhysicalKey.ShiftLeft);

                var W = Bounds.Width * Scaling;
                var H = Bounds.Height * Scaling;

                foreach (var key in _pressedKeys)
                {
                    if (Player.Position.X < 0) Player.Position = new Vector2D<float>(0, Player.Position.Y);
                    if (Player.Position.X > W - 50* Scaling) Player.Position = new Vector2D<float>((float)(W- 50* Scaling), Player.Position.Y);
                    if (Player.Position.Y < 0) Player.Position = new Vector2D<float>(Player.Position.X, 0);
                    if (Player.Position.Y > H - 70* Scaling) Player.Position = new Vector2D<float>(Player.Position.X, (float)(H - 70* Scaling));

                    Player.Move(key, isShift, (float)FixedDeltaTime);
                    if (key == PhysicalKey.M)
                    {
                        _bulletManagerPlayer.IsFiltr = true;
                    }
                }
                _bulletManagerPlayer.Update();
                //_bulletManager.Offset = new Vector2D<float>((float)Bounds.Width / 2f, (float)Bounds.Height / 2f);

                Boss.Update(_bulletManager, _bossAnimationSequence);
                Player.Update(_bulletManagerPlayer, Boss.CurrentPhase.Value);
                _bulletManager.Update();
                if (_bulletManager.IsTarget)
                {
                    float dx = (Player.Position.X + Player.Size.X / 2f) - _bulletManager.Offset.X;
                    float dy = (Player.Position.Y + Player.Size.Y / 2f) - _bulletManager.Offset.Y;
                    _bulletManager.DefaultAngle = MathF.Atan2(-dy, dx) * 180.0f / MathF.PI;
                }


                foreach (var bullet in _bulletManager.bulletArray)
                {
                    if (!bullet.IsActive) continue;

                    bool detect = Player.TypeCollision.Intersect(bullet.collision);

                    if (detect)
                    {
                        Player.Damage(_bulletManager.BulletDamage[0]);
                        bullet.IsActive = false;
                        continue;
                    }


                }
                foreach (var bullet in _bulletManagerPlayer.bulletArray)
                {
                    if (!bullet.IsActive) continue;

                    bool detect = Boss.TypeCollision.Intersect(bullet.collision);
                    if (detect)
                    {
                        float dmg = _bulletManagerPlayer.BulletDamage[0];
                        Boss.Damage(dmg, dealt => _vm?.AddScore(dealt));
                        bullet.IsActive = false;
                        continue;
                    }
                }

                foreach (var bulletPlayer in _bulletManagerPlayer.bulletArray)
                {
                    if (!bulletPlayer.IsActive) continue;
                    foreach (var bulletEnemy in _bulletManager.bulletArray)
                    {
                        if (!bulletEnemy.IsActive) continue;

                        if (MathF.Abs(bulletPlayer.Position.X - bulletEnemy.Position.X) > 20f * Scaling || MathF.Abs(bulletPlayer.Position.Y - bulletEnemy.Position.Y) > 20f * Scaling) continue;

                        bool detect = bulletPlayer.collision.Intersect(bulletEnemy.collision);

                        if (detect)
                        {

                            bulletPlayer.Damage(_bulletManager.BulletDamage[1]);
                            bulletEnemy.Damage(_bulletManagerPlayer.BulletDamage[1]);

                            if (bulletPlayer.BulletHealth <= 0) bulletPlayer.IsActive = false;
                            if (bulletEnemy.BulletHealth <= 0) bulletEnemy.IsActive = false;

                            break;
                        }

                    }
                }
                _bossAnimationSequence.Update();

                _accumulator -= FixedDeltaTime;
            }
        }


        foreach (var bullet in _bulletManager.bulletArray)
        {
            if (!bullet.IsActive) continue;
            Renderer.DrawSprite(
                _bulletManager.Sprite,
                bullet.Position,
                new Vector2D<float>(_bulletManager.BulletSize, _bulletManager.BulletSize),
                bullet.angle,
                new Vector3D<float>(_bulletManager.Color[0], _bulletManager.Color[1], _bulletManager.Color[2])
            );
        }

        foreach (var bullet in _bulletManagerPlayer.bulletArray)
        {
            if (!bullet.IsActive) continue;
            Renderer.DrawSprite(
                _bulletManagerPlayer.Sprite,
                bullet.Position,
                new Vector2D<float>(_bulletManagerPlayer.BulletSize, _bulletManagerPlayer.BulletSize),
                bullet.angle,
                new Vector3D<float>(_bulletManagerPlayer.Color[0], _bulletManagerPlayer.Color[1], _bulletManagerPlayer.Color[2])
            );
        }


        Player.Draw(Renderer);
        Boss.Draw(Renderer);

        Dispatcher.UIThread.Post(RequestNextFrameRendering, DispatcherPriority.Background);
        //RequestNextFrameRendering();
    }
}
