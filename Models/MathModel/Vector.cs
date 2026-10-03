using Avalonia.Controls.Templates;
using GAMENGINE.Models.Interface.Math;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.MathModel
{
    public class Vector3 : IVector
    {

        float[] _data = new float[3];

        public Vector3() {
            x = 0; y = 0; z = 0;
            _data[0] = x;
            _data[1] = y;
            _data[2] = z;
        }
        public Vector3(float _x, float _y, float _z) {
            x = _x; y = _y; z = _z;
            _data[0] = x;
            _data[1] = y;
            _data[2] = z;
        }
        public float x { get { return x; } set => x = value; }
        public float y { get { return y; } set => y = value; }
        public float z { get { return y; } set => y = value; }
        public float pad { get { return pad; } set => pad = value; }

        public Span<float> data { get { return _data; } set => _data = value.ToArray(); }

        public float this[int i]
        {
            get => data[i];
            set => data[i] = value;
        }

        public void Invert() {
            x = -x;
            y = -y;
            z = -z;
        }

        public float Magnitude() => MathF.Sqrt(x * x + y * y + z * z);
        public float SquareMagnitude() => x * x + y * y + z * z;
        public void Normalize()
        {
            float d = Magnitude();
            if (d > 0)
            {
                x /= d;
                y /= d;
                z /= d;
            }
        }

        public void AddScaledVector(IVector vec, float scale)
        {
            this.x += vec.x * scale;
            this.y += vec.y * scale;
            this.z += vec.z * scale;
        }

        public IVector ProductComponent(IVector vec) => new Vector3(this.x*vec.x,this.y*vec.y,this.z*vec.z);


        public void UpdateProductComponent(IVector vec)
        {
            this.x *= vec.x;
            this.y *= vec.y;
            this.z *= vec.z;
        }

        public float ScalarProduct(IVector vec) => x * vec.x + y * vec.y + z * vec.z;

        public IVector VectorProduct(IVector vec) => new Vector3(y * vec.z - z * vec.y, z * vec.x - x * vec.z, x * vec.y - y * vec.x);

        public void operator +=(Vector3 v) =>
            (x, y, z) = 
            (
                x += v.x,
                y += v.y,
                z += v.z
            );
        public void operator -=(Vector3 v) =>
            (x, y, z) = 
            (
                x -= v.x,
                y -= v.y,
                z -= v.z
            );
        public void operator %=(Vector3 v) 
        {
            IVector Vector3 = VectorProduct(v);
            this.x = Vector3.x; 
            this.y = Vector3.y; 
            this.z = Vector3.z; 
        }


        public void operator *=(float value) =>
            (x, y, z) =
            (
                x *= this.x * value,
                y *= this.y * value,
                z *= this.z * value
            );

        public static float operator *(Vector3 vecB, Vector3 vec) => vecB.x * vec.x + vecB.y * vec.y + vecB.z * vec.z;
        public static Vector3 operator *(Vector3 vec,float value) => new Vector3(vec.x * value, vec.y * value, vec.z * value);
        public static Vector3 operator +(Vector3 vec1, Vector3 vec2) => new Vector3(vec1.x+vec2.x,vec1.y+vec2.y,vec1.z+vec2.z);
        public static Vector3 operator -(Vector3 vec1, Vector3 vec2) => new Vector3(vec1.x-vec2.x,vec1.y-vec2.y,vec1.z-vec2.z);
        public static Vector3 operator %(Vector3 vecB, Vector3 vec) => new Vector3(vecB.y * vec.z - vecB.z * vec.y, vecB.z * vec.x - vecB.x * vec.z, vecB.x * vec.y - vecB.y * vec.x);
    }
    public class Vector2 : IVector
    {

        float[] _data = new float[2];

        public Vector2() {
            x = 0; y = 0;
            _data[0] = x;
            _data[1] = y;

        }
        public Vector2(float _x, float _y) {
            x = _x; y = _y;
            _data[0] = x;
            _data[1] = y;

        }
        public float x { get { return x; } set => x = value; }
        public float y { get { return y; } set => y = value; }
        public float z { get; set; }
        public float pad { get; set; }

        public Span<float> data { get { return _data; } set => _data = value.ToArray(); }

        public float this[int i]
        {
            get => data[i];
            set => data[i] = value;
        }

        public void Invert() {
            x = -x;
            y = -y;
        }

        public float Magnitude() => MathF.Sqrt(x * x + y * y);
        public float SquareMagnitude() => x * x + y * y;
        public void Normalize()
        {
            float d = Magnitude();
            if (d > 0)
            {
                x /= d;
                y /= d;
            }
        }

        public void AddScaledVector(IVector vec, float scale)
        {
            this.x += vec.x * scale;
            this.y += vec.y * scale;
        }

        public IVector ProductComponent(IVector vec) => new Vector2(this.x*vec.x,this.y*vec.y);


        public void UpdateProductComponent(IVector vec)
        {
            this.x *= vec.x;
            this.y *= vec.y;
            this.z *= vec.z;
        }

        public float ScalarProduct(IVector vec) => x * vec.x + y * vec.y;

        public IVector VectorProduct(IVector vec) => throw new NotSupportedException();

        public void operator +=(Vector2 v) =>
            (x, y) = 
            (
                x += v.x,
                y += v.y
            );
        public void operator -=(Vector2 v) =>
            (x, y) = 
            (
                x -= v.x,
                y -= v.y
            );

        public void operator *=(float value) =>
            (x, y) =
            (
                x *= this.x * value,
                y *= this.y * value
            );

        public static float operator *(Vector2 vecB, Vector2 vec) => vecB.x * vec.x + vecB.y * vec.y;
        public static Vector2 operator *(Vector2 vec,float value) => new Vector2(vec.x * value, vec.y * value);
        public static Vector2 operator +(Vector2 vec1, Vector2 vec2) => new Vector2(vec1.x+vec2.x,vec1.y+vec2.y);
        public static Vector2 operator -(Vector2 vec1, Vector2 vec2) => new Vector2(vec1.x-vec2.x,vec1.y-vec2.y);
       
    }

}
