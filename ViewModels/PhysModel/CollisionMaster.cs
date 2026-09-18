using GAMENGINE.Models.Phys;
using GAMENGINE.Models.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GAMENGINE.ViewModels.MathModel;

namespace GAMENGINE.ViewModels.PhysModel
{
    public class CollisionMaster : ICollision
    {
        readonly private CollisionMaster? _collsion;

        public CollisionMaster CollisionSystem { get { return this._collsion!; } }

        #region R = {(x,y,z) | min.x <= x <= max.x,min.y <= y <= max.y,min.z <= z <= max.z,}
        public struct AABB1 
        {
            public  Point min;
            public Point max;
        }
        #endregion

        #region R = {(x,y,z) | min.x <= x <= min.x+dx, min.y <= y <= min.y+dy,min.z <= z <= min.z+dz,}
        public struct AABB2 
        {
            public Point min;
            public float[] d; //(dx,dy,dz)
        }
        #endregion

        #region R = {(x,y,z) | |c.x - x|<=rx, |c.y - y|<=ry, |c.z - z| <= rz}
        public struct AABB3 
        {
            public  Point c;
            public float[] r; //(rx,ry,rz)
        }
        #endregion

        public bool TestAABB1(AABB1 a, AABB1 b) 
        {
            if (a.max.x < b.min.x || a.min.x > b.max.x) return false;
            if (a.max.y < b.min.y || a.min.y > b.max.y) return false;
            if (a.max.z < b.min.z || a.min.z > b.max.z) return false;
            return true;
        }
        public bool TestAABB2(AABB2 a, AABB2 b) 
        {
            float t;
            if ( (t=a.min.x-b.min.x)  > b.d[0] || -t > a.d[0] ) return false;
            if ( (t=a.min.y-b.min.y)  > b.d[1] || -t > a.d[1] ) return false;
            if ( (t=a.min.z-b.min.z)  > b.d[2] || -t > a.d[2] ) return false;
            return true;
        }

        public bool TestAABB3(AABB3 a, AABB3 b) 
        {
            if (MathF.Abs(a.c.x - b.c.x) > (a.r[0] + b.r[0])) return false;
            if (MathF.Abs(a.c.y - b.c.y) > (a.r[1] + b.r[1])) return false;
            if (MathF.Abs(a.c.z - b.c.z) > (a.r[2] + b.r[2])) return false;
            return true;
        }

        public bool TestAABB4(AABB3 a, AABB3 b) 
        {
            float r;
            r = a.r[0] + b.r[0];
            if ((uint)(a.c.x - b.c.x + r) > r + r) return false;
            r = a.r[1] + b.r[1];
            if ((uint)(a.c.y - b.c.y + r) > r + r) return false;
            r = a.r[2] + b.r[2];
            if ((uint)(a.c.z - b.c.z + r) > r + r) return false;
            return true;

        }

    }
}
