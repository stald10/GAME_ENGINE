using GAMENGINE.Models.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.MathModel
{
    public class Point : IPoint
    {

        public Point()
        {
            x = 0; y = 0; z = 0;
        }
        public Point(float _x, float _y, float _z)
        {
            x = _x; y = _y; z = _z;
        }
        public float x { get { return x; } set => x = value; }
        public float y { get { return y; } set => y = value; }
        public float z { get { return y; } set => y = value; }

        public static Vector3 operator +(Point p1, Point p2) => new Vector3(vec1.x + vec2.x, vec1.y + vec2.y, vec1.z + vec2.z);
        public static Vector3 operator -(Point p1, Point p2) => new Vector3(vec1.x - vec2.x, vec1.y - vec2.y, vec1.z - vec2.z);

    }
}
