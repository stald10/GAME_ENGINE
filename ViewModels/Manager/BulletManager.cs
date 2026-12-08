using System;
using Silk.NET.Maths;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Manager
{
    public class BulletManager
    {
        public float StartAngle { get => start_angle; set => start_angle = value; }
        public float DefaultAngle { get => default_angle; set => default_angle = value; }

        public Vector2D<float> Offset { get => _offset; set => _offset = value; }


        private float start_angle = 0;
        private float default_angle = 0;

        private Vector2D<float> _offset = new();


        public float dirX(float dist, float angle) 
        {
            return dist * MathF.Cos((angle * MathF.PI) / 180);

        }

        public float dirY(float dist, float angle) 
        {
            return dist * MathF.Sin((angle * MathF.PI) / 180);
        }

        void BulletPattern(int i, int j, float arrAngle, float bulletAngle) 
        {

        }
    }
}
