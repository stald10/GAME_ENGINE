using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAMENGINE.ViewModels.Graphics;
using System.Reflection.PortableExecutable;
using GAMENGINE.Models.MathModel;

using GAMENGINE.ViewModels.Object;
using GAMENGINE.Models.PhysModel;
using Silk.NET.OpenGL;
using Silk.NET.Maths;

namespace GAMENGINE.ViewModels.Object.Prefabs
{
    public class Bullet : IDisposable
    {
        private float speed = 1;
        private float ttl = 3000;
        private float acceleration = 0;
        private float curve = 0;
        private float angle = 0;
        private Vector2D<float> position = new();
        private Texture2D sprite;

        private float tick = 0;

        public Bullet(Vector2D<float> _position, float _angle, float _speed, float _acceleration, float _curve, float _ttl, Texture2D _sprite) 
        {
            position = _position;
            sprite = _sprite;
            speed = _speed;
            ttl = _ttl;
            acceleration = _acceleration;
            curve = _curve;
            angle = _angle;
            tick = 0;
        }

        public void Dispose()
        {
            sprite.Dispose();
            ttl = 0;
            acceleration = 0;
            speed = 0;
            curve = 0;
            angle = 0;
            position = new(0, 0);
        }

        public void MoveUpate() 
        {
            tick++;
            angle += curve;
            speed += acceleration;

            float xDir = MathF.Cos(angle*MathF.PI/180);
            float yDir = -MathF.Sin(angle*MathF.PI/180);

            position = new Vector2D<float>(position.X + xDir * speed, position.Y + yDir * speed);

            if (tick > ttl) Dispose();
            else if (position.X < 0 || position.X > 1400) Dispose();
            else if (position.Y < 0 || position.Y > 1400) Dispose();
        }

    }
}
