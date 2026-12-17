using GAMENGINE.Models.MathModel;
using GAMENGINE.Models.PhysModel;
using GAMENGINE.Models.State.BossPhase;
using GAMENGINE.ViewModels.Manager;
using GAMENGINE.ViewModels.Object;
using R3;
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
        public ReactiveProperty<float> Health { get; } = new(100f);
        public ReactiveProperty<float> MaxHealth { get; } = new(100f);
        public ReactiveProperty<int> CurrentPhase { get; } = new(1);

        private BossConfig? _config;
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
            MaxHealth.Value = config.MaxHealth;
            Health.Value = config.MaxHealth;
            CurrentPhase.Value = 0;
            Health.Value = config.MaxHealth;
            CurrentPhase.Value = 0;
            _currentWaypointIndex = 0;
            _waitTimer = 0;
            _phaseChanged = true;
        }

        public void Damage(float damage, Action<float>? onDamageDealt = null)
        {
            if (Health.Value <= 0) return;

            float actualDamage = MathF.Min(Health.Value, damage);
            Health.Value = MathF.Max(0, Health.Value - actualDamage);
            onDamageDealt?.Invoke(actualDamage);

            Color = new Vector3D<float>(1.0f, 0.0f, 0.0f);
            _damage = true;

            if (Health.Value <= 0 || _config == null || _config.Phases.Count == 0) return;

            int nextIndex = CurrentPhase.Value + 1;
            if (nextIndex < _config.Phases.Count)
            {
                float hpPercent = (Health.Value / MaxHealth.Value) * 100f;
                if (hpPercent <= _config.Phases[nextIndex].TriggerHpPercent)
                {
                    CurrentPhase.Value = nextIndex;
                    _currentWaypointIndex = 0;
                    _waitTimer = 0;
                    _phaseChanged = true;
                }
            }
        }

        public void Reset(Vector2D<float> startPosition)
        {
            Position = startPosition;
            Color = new Vector3D<float>(1.0f, 1.0f, 1.0f);
            _damage = false;
            _damageTimer = 0;

            if (_config != null)
            {
                LoadConfig(_config);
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

            var phase = _config.Phases[CurrentPhase.Value];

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

