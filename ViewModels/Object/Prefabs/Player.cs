using Avalonia.Input;
using Avalonia.OpenGL.Controls;
using GAMENGINE.Models.MathModel;
using GAMENGINE.Models.PhysModel;
using GAMENGINE.Models.State.BossPhase;
using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.ViewModels.Manager;
using GAMENGINE.ViewModels.Object;
using Microsoft.VisualBasic.FileIO;
using R3;
using Silk.NET.DXGI;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Object.Prefabs
{


    public class Player : GameObject
    {

        public ReactiveProperty<float> Health { get; } = new(100f);
        public float Speed { get => speed; set => speed = value; }

        private float health = 100;
        private float speed = 15;
        private int _damageTimer = 0;

        private int _powerState = -1;

        private PlayerConfig? _config;

        private bool _damage = false;

        public Player(GL gl) : base(gl)
        {
            TypeCollision = new Sphere(new Point(Position.X + 25f, Position.Y + 50f,0),3f);
        }

        public void LoadConfig(PlayerConfig config) 
        {
            _config = config;
            _powerState = -1;
        }

        public void Damage(float damage) 
        {
            Health.Value = System.Math.Max(0, Health.Value - damage);
            _damage = true;
            Color = new Vector3D<float>(1.0f, 0.0f, 0.0f);
        }

        public void PlayerDestroy() 
        {
            if (health <= 0) base.Dispose();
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
            manager.DefaultAngle = 90f; 
            manager.FireRate = p.FireRate;
            manager.BulletSpeed = p.BulletSpeed;
            manager.BulletAcceleration = p.BulletAcceleration;
            manager.BulletCurve = p.BulletCurve;
            manager.Sprite = ResourceManager.GetTexture($"{p.SpritePattern}");
            manager.BulletSize = p.BulletSize > 0 ? p.BulletSize : 16f;
            manager.Radius = p.Radius > 0 ? p.Radius : 6f;
            manager.Color = (p.Color != null && p.Color.Count >= 3) ? p.Color : new() { 1f, 1f, 1f };
            manager.BulletDamage = p.BulletDamage;
        }

        public void Update(BulletManager bulletManager, int phase) 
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

            int clampedPhase = System.Math.Clamp(phase, 0, _config.PowerUp.Count - 1);
            if (clampedPhase != _powerState) 
            {
                bulletManager.bulletArray.Clear();
                ApplyPattern(bulletManager, _config!.PowerUp[clampedPhase].Pattern);
                _powerState = clampedPhase;
            }
        }

        public void Reset(Vector2D<float> startPosition)
        {
            Health.Value = 100f;
            Position = startPosition;
            Color = new Vector3D<float>(1.0f, 1.0f, 1.0f);
            _damage = false;
            _damageTimer = 0;
            _powerState = -1;

            if (TypeCollision is Sphere collision)
            {
                collision.c.x = Position.X + Size.X / 2f;
                collision.c.y = Position.Y + Size.Y / 2f;
            }
        }

        public void Move(PhysicalKey input, bool shift ,float dt) 
        {

            var dir = input switch
            {
                PhysicalKey.W => new Vector2D<float>(0, -1),
                PhysicalKey.A => new Vector2D<float>(-1, 0),
                PhysicalKey.S => new Vector2D<float>(0, 1),
                PhysicalKey.D => new Vector2D<float>(1, 0),
                _ => new Vector2D<float>(0,0)
            };

            if (dir.LengthSquared > 0)
            {
                dir = Vector2D.Normalize(dir);
            }

            float curSpeed = shift ? (speed / 4.0f) : speed;

            System.Diagnostics.Debug.WriteLine(curSpeed);

            Position += dir * curSpeed * dt ;

            if (TypeCollision is Sphere Collision) 
            {
                Collision.c.x = Position.X + Size.X / 2;
                Collision.c.y = Position.Y + Size.Y /2;
                TypeCollision = Collision;
            }   
        }

    }
}
