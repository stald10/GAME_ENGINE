using GAMENGINE.Models.Interface.Phys;
using GAMENGINE.Models.Interface.Math;
using GAMENGINE.Models.MathModel;
using Silk.NET.Direct3D11;
using Silk.NET.Vulkan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.PhysModel
{
    #region R = {(x,y,z) | min.x <= x <= max.x,min.y <= y <= max.y,min.z <= z <= max.z,}
    public class AABB1 : ICollider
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
        static public bool Intersect(ICollider b)
        {
            var _b = (AABB1)b;
            if (_aabb!.max.x < _b.min.x || _aabb.min.x > _b.max.x) return false;
            if (_aabb.max.y < _b.min.y || _aabb.min.y > _b.max.y) return false;
            if (_aabb.max.z < _b.min.z || _aabb.min.z > _b.max.z) return false;
            return true;
        }
    }
    #endregion

    #region R = {(x,y,z) | min.x <= x <= min.x+dx, min.y <= y <= min.y+dy,min.z <= z <= min.z+dz,}
    public class AABB2 : ICollider
    {
        static private AABB2? _aabb;
        public Point min;
        public float[] d; //(dx,dy,dz)
        public AABB2(Point _min, float[] _d)
        {
            min = _min;
            d = _d;
            _aabb = this;
        }

        public static bool Intersect(ICollider b)
        {
            var _b = (AABB2)b;
            float t;
            if ((t = _aabb!.min.x - _b.min.x) > _b.d[0] || -t > _aabb.d[0]) return false;
            if ((t = _aabb.min.y - _b.min.y) > _b.d[1] || -t > _aabb.d[1]) return false;
            if ((t = _aabb.min.z - _b.min.z) > _b.d[2] || -t > _aabb.d[2]) return false;
            return true;
        }
    }
    #endregion

    #region R = {(x,y,z) | |c.x - x|<=rx, |c.y - y|<=ry, |c.z - z| <= rz}

    public class AABB3 : ICollider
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
        public static bool Intersect(ICollider b)
        {
            var _b = (AABB3)b;
            if (MathF.Abs(_aabb!.c.x - _b.c.x) > (_aabb.r[0] + _b.r[0])) return false;
            if (MathF.Abs(_aabb.c.y - _b.c.y) > (_aabb.r[1] + _b.r[1])) return false;
            if (MathF.Abs(_aabb.c.z - _b.c.z) > (_aabb.r[2] + _b.r[2])) return false;
            return true;
        }
        public static bool IntersectOptimizeAABB(ICollider b)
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

    #region R = {(x,y,z) | (x-c.x)^2 + (y-c.y)^2 + (z-c.z)^2 <= r^2}

    public class Sphere : ICollider
    {
        public Point c;
        public float r;
        static private Sphere? _sphere;

        public Sphere(Point _c, float _r)
        {
            c = _c;
            r = _r;
            _sphere = this;
        }

        public static bool Intersect(ICollider b)
        {
            var _b = (Sphere)b;
            Vector3 d = _sphere!.c - _b.c;


            float dist2 = d * d;
            float rad = _sphere.r + _b.r;
            return dist2 <= rad * rad;
        }
    }

    #endregion
    public static class CollisionSystem
    {
        /// <summary>
        /// Апдейт коллизии типа AABB1 при изменениях объекта
        /// </summary>
        /// <param name="a">Исходный AABB</param>
        /// <param name="b">Новый AABB</param>
        /// <param name="m">Матрица поворота</param>
        /// <param name="t">Направление вдоль чего изменять</param>
        static public void UpdateAABB1(AABB1 a, AABB1 b, Matrix3 m, Vector3 t)
        {
            for (int i = 0; i < 3; ++i)
            {
                b.min[i] = b.max[i] = t[i];
                for (int j = 0; j < 3; ++j)
                {
                    float e = m[i + 3 * j] * a.min[j];
                    float f = m[i + 3 * j] * a.max[j];
                    if (e < f)
                    {
                        b.min[i] += e;
                        b.max[i] += f;
                    }
                    else
                    {
                        b.min[i] += f;
                        b.max[i] += e;
                    }
                }
            }
        }

        static public void UpdateAABB3(AABB3 a, AABB3 b, Matrix3 m, Vector3 t)
        {
            for (int i = 0; i < 3; ++i)
            {
                b.c[i] = t[i];
                b.r[i] = 0.0f;
                for (int j = 0; j < 3; ++j)
                {
                    b.c[i] += m[i + 3 * j] * a.c[j];
                    b.r[i] += MathF.Abs(m[i + 3 * j]) * a.r[j];
                }
            }
        }


        //Поиск самой удалённой/близкой точки, для построения коллизии
        static public void ExtremumPointsAlongDirection(Vector3 dir, Point[] pt, int n, int imin, int imax)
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

        /// <summary>
        /// Поиск индексов, определяющих AABB. Возвращается min,max
        /// </summary>
        static public void MostSeparatedPointsOnAABB(int min, int max, Point[] pt, int numPts)
        {
            int minx = 0, maxx = 0, miny = 0, maxy = 0, minz = 0, maxz = 0;
            for (int i = 1; i < numPts; ++i)
            {
                if (pt[i].x < pt[minx].x) minx = i;
                if (pt[i].x > pt[maxx].x) maxx = i;
                if (pt[i].y < pt[miny].y) miny = i;
                if (pt[i].y > pt[maxy].y) maxy = i;
                if (pt[i].z < pt[minz].z) minz = i;
                if (pt[i].z > pt[maxz].z) maxz = i;
            }

            float dist2x = (pt[maxx] - pt[minx]) * (pt[maxx] - pt[minx]);
            float dist2y = (pt[maxy] - pt[miny]) * (pt[maxy] - pt[miny]);
            float dist2z = (pt[maxz] - pt[minz]) * (pt[maxz] - pt[minz]);

            min = minx;
            max = maxx;

            if (dist2y > dist2x && dist2y > dist2z)
            {
                max = maxy;
                min = miny;
            }
            if (dist2z > dist2x && dist2z > dist2y)
            {
                max = maxz;
                min = minz;
            }
        }

        static public void SphereFromDistantPoints(Sphere s, Point[] pt, int numPts)
        {
            //Поиск наиболее отдалённой пары точек для формирования AABB
            int min = 0, max = 0;
            MostSeparatedPointsOnAABB(min, max, pt, numPts);

            var ps = (pt[min] + pt[max]) * 0.5f;

            s.c.x = ps.x;
            s.c.y = ps.y;
            s.c.z = ps.z;

            s.r = (pt[max] - s.c) * (pt[max] - s.c);
            s.r = MathF.Sqrt(s.r);
        }

        static public void SphereOfSphereAndPt(Sphere s, Point p) 
        {
            Vector3 d = p - s.c;
            float dist2 = d * d;

            if (dist2 > s.r * s.r) 
            {
                float dist = MathF.Sqrt(dist2);
                float newRad = (s.r + dist) * 0.5f;
                float k = (newRad - s.r) / dist;
                s.r = newRad;
                var sc = d * k;

                s.c.x += sc.x;
                s.c.y += sc.y;
                s.c.z += sc.z;
            }
        }

        // Построение ограничивающей сферы
        static public void RitterSphere(Sphere s, Point[] pt, int numPts) 
        {
            SphereFromDistantPoints(s, pt, numPts);

            for (int i = 0; i < numPts; ++i) 
            {
                SphereOfSphereAndPt(s, pt[i]);
            }
        }

    }
}
