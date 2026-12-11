using GAMENGINE.Models.MathModel;
using GAMENGINE.Models.PhysModel;
using GAMENGINE.Models.State.BossPhase;
using GAMENGINE.ViewModels.Manager;
using GAMENGINE.ViewModels.Object;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Object.Prefabs
{
    public class Enemy : GameObject
    {
        public float Health { get => _health; set => _health = value; }
        public float MaxHealth { get; private set; } = 100f;
        public int CurrentPhase { get => _currentPhaseIndex; }

        private float _health = 100f;
        private BossConfig? _config;
        private int _currentPhaseIndex = 0;
        private int _currentWaypointIndex = 0;
        private int _waitTimer = 0;
        private int _damageTimer = 0;

        private bool _damage = false;
        private bool _phaseChanged = true;


        public Enemy(GL gl) : base(gl)
        {
            TypeCollision = new Sphere(new Point(Position.X + 56f, Position.Y + 56f, 0), 30f);
        }

        public void LoadConfig(BossConfig config)
        {
            _config = config;
            MaxHealth = config.MaxHealth;
            _health = config.MaxHealth;
            _currentPhaseIndex = 0;
            _currentWaypointIndex = 0;
            _waitTimer = 0;
            _phaseChanged = true;
        }

        public void Damage(float damage)
        {
            _health -= damage;
            if (_health < 0) _health = MaxHealth;
            Color = new Vector3D<float>(1.0f, 0.0f, 0.0f);
            _damage = true;

            System.Diagnostics.Debug.WriteLine(_health);

            if (_config == null || _config.Phases.Count == 0) return;

            
            int nextIndex = _currentPhaseIndex + 1;
            if (nextIndex < _config.Phases.Count)
            {
                float hpPercent = (_health / MaxHealth) * 100f;
                if (hpPercent <= _config.Phases[nextIndex].TriggerHpPercent)
                {
                    _currentPhaseIndex = nextIndex;
                    _currentWaypointIndex = 0;
                    _waitTimer = 0;
                    _phaseChanged = true;
                    System.Diagnostics.Debug.WriteLine($"Переход на фазу {_currentPhaseIndex + 1}!");
                }
            }
            
        }

        public void Update(BulletManager bulletManager, AnimatorManager animator)
        {


            if (_damage) 
            {
                _damageTimer++;
                if (_damageTimer >= 50) 
                {
                    Color = new Vector3D<float>(1.0f, 1.0f, 1.0f);
                    _damage = false;
                    _damageTimer = 0;
                }
            }

            if (_config == null || _config.Phases.Count == 0) return;

            var phase = _config.Phases[_currentPhaseIndex];

            if (_phaseChanged)
            {
                _phaseChanged = false;
                bulletManager.bulletArray.Clear();
                bulletManager.StartAngle = 0f;
                ApplyPattern(bulletManager, phase.Pattern);
            }

         
            if (phase.Waypoints.Count > 0)
            {
                var wp = phase.Waypoints[_currentWaypointIndex];
                var targetPos = new Vector2D<float>(wp.X - Size.X / 2f, wp.Y - Size.Y / 2f);
                var diff = targetPos - Position;

                if (diff.LengthSquared > 4.0f) 
                {
                
                    if (diff.X < -2f) animator.SetState(AnimatorManager.State.MoveLeft);
                    else if (diff.X > 2f) animator.SetState(AnimatorManager.State.MoveRight);
                    else animator.SetState(AnimatorManager.State.Idle);

                    Position = Vector2D.Lerp(Position, targetPos, phase.LerpFactor);
                }
                else
                {
                    Position = targetPos;
                    animator.SetState(AnimatorManager.State.Idle);

                    _waitTimer++;
                    if (_waitTimer >= wp.WaitFrames)
                    {
                        _waitTimer = 0;
                        _currentWaypointIndex = (_currentWaypointIndex + 1) % phase.Waypoints.Count;
                    }
                }
            }

        
            var center = new Vector2D<float>(Position.X + Size.X / 2f, Position.Y + Size.Y / 2f);
            bulletManager.Offset = center;

            if (TypeCollision is Sphere collision)
            {
                collision.c.x = center.X;
                collision.c.y = center.Y;
            }
        }

        private void ApplyPattern(BulletManager manager, PatternConfig p)
        {
            manager.PatternArrays = p.PatternArrays;
            manager.BulletsPerArray = p.BulletsPerArray;
            manager.ArrayAngle = p.ArrayAngle;
            manager.SpinRate = p.SpinRate;
            manager.SpinModificator = p.SpinModificator;
            manager.MaxSpinRate = p.MaxSpinRate;
            manager.InvertSpin = p.InvertSpin;
            manager.IsTarget = p.IsTarget;
            manager.FireRate = p.FireRate;
            manager.BulletSpeed = p.BulletSpeed;
            manager.BulletAcceleration = p.BulletAcceleration;
            manager.BulletCurve = p.BulletCurve;
            manager.Sprite = ResourceManager.GetTexture($"{p.SpritePattern}");
            manager.BulletSize = p.BulletSize > 0 ? p.BulletSize : 16f;
            manager.Radius = p.Radius > 0 ? p.Radius : 5f;
            manager.Color = (p.Color != null && p.Color.Count >= 3) ? p.Color : new() { 1f, 1f, 1f };
            manager.BulletDamage = p.BulletDamage;
        }
    }




}

