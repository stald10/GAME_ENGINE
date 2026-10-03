using GAMENGINE.Models.Interface.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.MathModel
{
    public class Point : IPoint
    {

        private float[] _data = new float[3];

        public Point()
        {
            x = 0; y = 0; z = 0;
            _data[0] = x;
            _data[1] = y;
            _data[2] = z;
        }
        public Point(float _x, float _y, float _z)
        {
            x = _x; y = _y; z = _z;
            _data[0] = x;
            _data[1] = y;
            _data[2] = z;
        }
        public float x { get { return x; } set => x = value; }
        public float y { get { return y; } set => y = value; }
        public float z { get { return y; } set => y = value; }

        public Span<float> data { get { return _data; } set => _data = value.ToArray(); }

        public static Vector3 operator +(Point p1, Point p2) => new Vector3(p1.x + p2.x, p1.y + p2.y, p1.z + p2.z);
        public static Vector3 operator -(Point p1, Point p2) => new Vector3(p1.x - p2.x, p1.y - p2.y, p1.z - p2.z);
        public static Point operator *(Point p1, float val) => new Point(p1.x * val, p1.y * val, p1.z * val);

        public float this[int i] 
        {
            get => data[i];
            set => data[i] = value;
        }



    }
}
