using GAMENGINE.Models.MathModel;
using GAMENGINE.Models.PhysModel;
using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.ViewModels.Object;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Object.Prefabs
{
    public class Bullet
    {
        private float speed = 1;
        private float ttl = 3000;
        private float acceleration = 0;
        private float curve = 0;
        public float angle = 0;
        public Vector2D<float> Position = new();
        public bool IsActive = true;

        public Sphere collision = new();

        public float BulletHealth { get => health; set => health = value; }

        private float health = 1f;

        private float tick = 0;

        public Bullet(Vector2D<float> _position, float _angle, float _speed, float _acceleration, float _curve, float _ttl, Sphere _collsion) 
        {
            Position = _position;           
            speed = _speed;
            ttl = _ttl;
            acceleration = _acceleration;
            curve = _curve;
            angle = _angle;
            tick = 0;

            collision = _collsion;
        }

        public void Damage(float _damage) 
        {
            health -= _damage;
        }

        public void MoveUpdate() 
        {
            if (!IsActive) return;

            tick++;
            angle += curve;
            speed += acceleration;

            float rad = angle * MathF.PI / 180f;
            Position = new Vector2D<float>(
                Position.X + MathF.Cos(rad) * speed,
                Position.Y - MathF.Sin(rad) * speed
            );

            collision.c.x = Position.X + 8f;
            collision.c.y = Position.Y + 8f;

            if (tick > ttl || Position.X < -50 || Position.X > 1500 || Position.Y < -50 || Position.Y > 1500)
            {
                IsActive = false;
            }
        }

    }
}
