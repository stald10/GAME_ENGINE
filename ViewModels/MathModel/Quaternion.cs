using GAMENGINE.Models.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.MathModel
{
    public class Quaternion
    {

        public float r { get; set; }
        public float i { get; set; }
        public float j { get; set; }
        public float k { get; set; }
        public Quaternion() 
        {
            r = 0;
            i = 0;
            j = 0;
            k = 0;
        }
        public Quaternion(float _r, float _i, float _j, float _k) 
        {
            r = _r;
            i = _i;
            j = _j;
            k = _k;
        }

        public void Normalize() 
        {
            float d = r*r + i*i + j*j + k*k;

            d = 1.0f / MathF.Sqrt(d);

            r *= d;
            i *= d;
            j *= d;
            k *= d;
        }

        public void operator *=(Quaternion mult) 
        {
            Quaternion q = this;

            r = q.r * mult.r - q.i * mult.i - 
                q.j * mult.j - q.k * mult.k;

            i = q.r * mult.i + q.i * mult.r +
                q.j * mult.k - q.k * mult.j;

            j = q.r * mult.j + q.j * mult.r +
                q.k * mult.i - q.i * mult.k;

            k = q.r * mult.k + q.k * mult.r +
                q.i * mult.j - q.j * mult.i;
        }

        public void AddScaledVector(Vector3 vec,float scale) 
        {
            Quaternion q = new Quaternion(0, vec.x*scale, vec.y*scale, vec.z*scale);
            q *= this;
            r += q.r * 0.5f;
            i += q.i * 0.5f;
            j += q.j * 0.5f;
            k += q.k * 0.5f;
        }

        public void RotateByVector(Vector3 vec) 
        {
            Quaternion q = new Quaternion(0,vec.x,vec.y,vec.z);
            r *= q.r;
            i *= q.i;
            j *= q.j;
            k *= q.k;
        }

    }
}
