using System;
using Silk.NET.Maths;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.ViewModels.Object.Prefabs;

namespace GAMENGINE.ViewModels.Manager
{
    public class BulletManager
    {
        public float StartAngle { get => start_angle; set => start_angle = value; }
        public float DefaultAngle { get => default_angle; set => default_angle = value; }
        public float ObjectWidth { get => _objW; set => _objW = value; }
        public float ObjectHeight { get => _objH; set => _objH = value; }
        public float BulletSpeed { get => _speed; set => _speed = value; }
        public float BulletTTL { get => _ttl; set => _ttl = value; }
        public float BulletAcceleration { get => _acceleration; set => _acceleration = value; }
        public float BulletCurve { get => _curve; set => _curve = value; }

        public Texture2D Sprite { get; set;}


        public Vector2D<float> Offset { get => _offset; set => _offset = value; }

        public List<Bullet> bulletArray = new();

        private float start_angle = 0;
        private float default_angle = 0;

        private float _objW = 0;
        private float _objH = 0;

        private float _speed = 1;
        private float _ttl = 3000;
        private float _acceleration = 0;
        private float _curve = 0;


        private Vector2D<float> _offset = new();


        public float dirX(float dist, float angle)
        {
            return dist * MathF.Cos((angle * MathF.PI) / 180);

        }

        public float dirY(float dist, float angle)
        {
            return dist * MathF.Sin((angle * MathF.PI) / 180);
        }

        public void BulletPattern(int i, int j, float arrAngle, float bulletAngle)
        {
            float ang = default_angle + (bulletAngle * i) + (arrAngle * j) + start_angle;


            var pos = new Vector2D<float>(_offset.X + dirX(_objW, ang), _offset.Y + dirY(_objH, ang));

            var Bullet = new Bullet(pos,ang, _speed,_acceleration,_curve,_ttl,Sprite);


            bulletArray.Add(Bullet);
        }
    }
}
