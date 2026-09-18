using GAMENGINE.Models.Math;
using GAMENGINE.Models.Phys;
using GAMENGINE.ViewModels.MathModel;
using Silk.NET.Direct3D11;
using Silk.NET.Vulkan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.PhysModel
{
    #region R = {(x,y,z) | min.x <= x <= max.x,min.y <= y <= max.y,min.z <= z <= max.z,}
    public class AABB1 : IAABB
    {
        static private AABB1? _aabb;
        public Point min { get; set; }
        public Point max { get; set; }

        public AABB1(Point _min, Point _max) 
        {
            min = _min;
            max = _max;
            _aabb = this;
        }
        static public bool IntersectAABB(IAABB b)
        {
            var _b = (AABB1)b;
            if (_aabb!.max.x < _b.min.x || _aabb.min.x > _b.max.x) return false;
            if (_aabb.max.y <  _b.min.y || _aabb.min.y > _b.max.y) return false;
            if (_aabb.max.z <  _b.min.z || _aabb.min.z > _b.max.z) return false;
            return true;
        }
    }
    #endregion

    #region R = {(x,y,z) | min.x <= x <= min.x+dx, min.y <= y <= min.y+dy,min.z <= z <= min.z+dz,}
    public class AABB2 : IAABB
    {
        static private AABB2? _aabb;
        public Point min;
        public float[] d; //(dx,dy,dz)
        public AABB2(Point _min, float[] _d)
        {
            min = _min;
            d   = _d;
            _aabb = this;
        }

        public static bool IntersectAABB(IAABB b)
        {
            var _b = (AABB2)b;
            float t;
            if ((t = _aabb!.min.x - _b.min.x) > _b.d[0] || -t > _aabb.d[0]) return false;
            if ((t = _aabb.min.y  - _b.min.y) > _b.d[1] || -t > _aabb.d[1]) return false;
            if ((t = _aabb.min.z  - _b.min.z) > _b.d[2] || -t > _aabb.d[2]) return false;
            return true;
        }
    }
    #endregion

    #region R = {(x,y,z) | |c.x - x|<=rx, |c.y - y|<=ry, |c.z - z| <= rz}

    public class AABB3 : IAABB
    {
        static private AABB3? _aabb;
        public Point c;
        public float[] r; //(rx,ry,rz)
        public AABB3(Point _c, float[] _r)
        {
            c = _c;
            r = _r;
            _aabb = this;
        }
        public static bool IntersectAABB(IAABB b)
        {
            var _b = (AABB3)b;
            if (MathF.Abs(_aabb!.c.x - _b.c.x) > (_aabb.r[0] + _b.r[0])) return false;
            if (MathF.Abs(_aabb.c.y - _b.c.y)  > (_aabb.r[1] + _b.r[1])) return false;
            if (MathF.Abs(_aabb.c.z - _b.c.z)  > (_aabb.r[2] + _b.r[2])) return false;
            return true;
        }
        public static bool IntersectOptimizeAABB(IAABB b)
        {
            var _b = (AABB3)b;
            float r;
            r = _aabb!.r[0] + _b.r[0];
            if ((uint)(_aabb.c.x - _b.c.x + r) > r + r) return false;
            r = _aabb.r[1] + _b.r[1];
            if ((uint)(_aabb.c.y - _b.c.y + r) > r + r) return false;
            r = _aabb.r[2] + _b.r[2];
            if ((uint)(_aabb.c.z - _b.c.z + r) > r + r) return false;
            return true;
        }

    }

    #endregion

    public class CollisionMaster
    {
        readonly private CollisionMaster? _collsion;

        public CollisionMaster CollisionSystem { get { return this._collsion!; } }

        //Поиск самой удалённой/близкой точки, для построения коллизии
        public void ExtremumPointsAlongDirection(Vector3 dir, Point[] pt, int n, int imin, int imax)
        {
            float minproj = float.MaxValue, maxproj = -float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var p = pt[i];
                float proj = new Vector3(p.x, p.y, p.z) * dir;
                if (proj < minproj)
                {
                    minproj = proj;
                    imin = i;
                }
                if (proj > maxproj)
                {
                    maxproj = proj;
                    imax = i;
                }
            }
        }

    }
}
