using GAMENGINE.Models.Math;
using Silk.NET.Vulkan;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.MathModel
{

    public struct Plane 
    {
        public Vector3 n;
        public float d;
    }

    public class Algebra
    {
        readonly private Algebra? _algebra;

        public Algebra AlgebraSystem { get { return this._algebra!; } }

        public float TriangleArea2D(float x1, float y1, float x2, float y2, float x3, float y3) => (x1-x2)*(y2-y3)-(x2-x3)*(y1-y2);

        public void BarycentricArea(Point a, Point b, Point c, Point p, Vector3 res) 
        {
            Vector3 m = (b - a) % (c - a);
            float nu, nv, ood;
            float x = MathF.Abs(m.x), y = MathF.Abs(m.y), z = MathF.Abs(m.z);

            if (x >= y && x >= z)
            {
                nu = TriangleArea2D(p.y, p.z, b.y, b.z, c.y, c.z);
                nv = TriangleArea2D(p.y, p.z, c.y, c.z, a.y, a.z);
                ood = 1.0f / m.x;
            }
            else if (y >= x && y >= z)
            {
                nu = TriangleArea2D(p.x, p.z, b.x, b.z, c.x, c.z);
                nv = TriangleArea2D(p.x, p.z, c.x, c.z, a.x, a.z);
                ood = 1.0f / -m.y;
            }
            else 
            {
                nu = TriangleArea2D(p.x, p.y, b.x, b.y, c.x, c.y);
                nv = TriangleArea2D(p.x, p.y, c.x, c.y, a.x, a.y);
                ood = 1.0f / m.z;
            }

            res.x = nu * ood;
            res.y = nv * ood;
            res.z = 1.0f - res.x - res.y;
        }
        public void Barycentric(Point a, Point b, Point c, Point p, Vector3 res)
        {
            Vector3 v0 = b - a, v1 = c - a, v2 = p - a;
            float d00 = v0 * v0;
            float d01 = v0 * v1;
            float d11 = v1 * v1;
            float d20 = v2 * v0;
            float d21 = v2 * v1;
            float denom = d00 * d11 - d01 * d01;
            if (denom > 0) 
            {
                res.x = (d11 * d20 - d01 * d21) / denom;
                res.y = (d00 * d21 - d01 * d20) / denom;
                res.z = (1.0f - res.x - res.y);
            } 
        }

        public bool IsPointInTriangle(Point p, Point a, Point b, Point c) 
        {
            Vector3 res = new Vector3();
            BarycentricArea(a, b, c, p, res);
            return res.y >= 0.0f && res.z >= 0.0f && (res.y + res.z) <= 1.0f;
        }

        public Plane ComputePlane(Point a, Point b, Point c) 
        {
            Plane p;
            var n = (b - a) % (c - a);
            n.Normalize();
            p.n = n;
            p.d = p.n * new Vector3(a.x,a.y,a.z);
            return p;
        }

    }
}
