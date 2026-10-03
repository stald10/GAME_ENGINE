using GAMENGINE.Models.Interface.Math;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GAMENGINE.Models.MathModel
{
    public class Matrix3 : IMatrix
    {
        float[] _data = new float[9];
        public Span<float> data { get { return _data; } set => _data = value.ToArray(); }

        public void SetOrientation(Quaternion q) 
        {
            data[0] = 1 - (2*q.j*q.j + 2*q.k*q.k);
            data[1] = 2 * (q.i*q.j + q.k*q.r);
            data[2] = 2 * (q.i*q.k - q.j*q.r);
            data[3] = 2 * (q.i*q.j - q.k*q.r);
            data[4] = 1 - 2 * (q.i*q.i + q.k*q.k);
            data[5] = 2 * (q.j * q.k + q.i * q.r);
            data[6] = 2 * (q.i * q.k + q.j * q.r);
            data[7] = 2 * (q.j * q.k - q.i * q.r);
            data[8] = 1 - 2 * (q.i * q.i + q.j * q.j);
        }

        void SetTranspose(IMatrix m) 
        {
            data[0] = m.data[0];
            data[1] = m.data[3];
            data[2] = m.data[6];
            data[3] = m.data[1];
            data[4] = m.data[4];
            data[5] = m.data[7];
            data[6] = m.data[2];
            data[7] = m.data[5];
            data[8] = m.data[8];
        }

        public IMatrix Transpose() 
        {
            Matrix3 res = new();
            res.SetTranspose(this);
            return res;
        }

        public IMatrix Inverse()
        {
            Matrix3 res = new();
            res.SetInverse(this);
            return res;

        }
        public void Invert() => SetInverse(this);

        public void SetInverse(IMatrix m)
        {
            float t4 = m.data[0] * m.data[4];
            float t6 = m.data[0] * m.data[5];
            float t8 = m.data[1] * m.data[3];
            float t10 = m.data[2] * m.data[3];
            float t12 = m.data[1] * m.data[6];
            float t14 = m.data[2] * m.data[6];

            float t16 = (t4 * m.data[8] - t6 * m.data[7] - t8 * m.data[8] +
                         t10 * m.data[7] + t12 * m.data[5] - t14 * m.data[4]);
            
            if (t16 < 1e-14) return;

            float t17 = 1 / t16;

            data[0] = (m.data[4] * m.data[8] - m.data[5] * m.data[7]) * t17;
            data[1] = -(m.data[1] * m.data[8] - m.data[2] * m.data[7]) * t17;
            data[2] = (m.data[1] * m.data[5] - m.data[2] * m.data[4]) * t17;
            data[3] = -(m.data[3] * m.data[8] - m.data[5] * m.data[6]) * t17;
            data[4] = (m.data[0] * m.data[8] - t14) * t17;
            data[5] = -(t6-t10) * t17;
            data[6] = (m.data[3] * m.data[7] - m.data[4] * m.data[6]) * t17;
            data[7] = -(m.data[0] * m.data[7] - t12) * t17;
            data[8] = (t4-t8) * t17;
        }

        public static Matrix3 operator *(Matrix3 first, Matrix3 second) 
        {
            Matrix3 matrix = new Matrix3();

            matrix.data[0] = first.data[0] * second.data[0] + first.data[1] * second.data[3] + first.data[2] * second.data[6];

            matrix.data[1] = first.data[0] * second.data[1] + first.data[1] * second.data[4] + first.data[2] * second.data[7];

            matrix.data[2] = first.data[0] * second.data[2] + first.data[1] * second.data[5] + first.data[2] * second.data[8];


            matrix.data[3] = first.data[3] * second.data[0] + first.data[4] * second.data[3] + first.data[5] * second.data[6];
                                                                                                          
            matrix.data[4] = first.data[3] * second.data[1] + first.data[4] * second.data[4] + first.data[5] * second.data[7];
                                                                                                          
            matrix.data[5] = first.data[3] * second.data[2] + first.data[4] * second.data[5] + first.data[5] * second.data[8];


            matrix.data[6] = first.data[6] * second.data[0] + first.data[7] * second.data[3] + first.data[8] * second.data[6];
                                                                                                          
            matrix.data[7] = first.data[6] * second.data[1] + first.data[7] * second.data[4] + first.data[8] * second.data[7];
                                                                                                          
            matrix.data[8] = first.data[6] * second.data[2] + first.data[7] * second.data[5] + first.data[8] * second.data[8];

            return matrix;

        }

        public float this[int i]
        {
            get => data[i];
            set => data[i] = value;
        }
    }
    public class Matrix4 : IMatrix
    {
        float[] _data = new float[16];
        public Span<float> data { get { return _data; } set => _data = value.ToArray(); }

        public float this[int i]
        {
            get => data[i];
            set => data[i] = value;
        }
        public Vector3 TransformDirection(Vector3 vec) 
        {
            return new Vector3(
                vec.x * data[0] +
                vec.y * data[1] +
                vec.z * data[2],

                vec.x * data[4] +
                vec.y * data[5] +
                vec.z * data[6],

                vec.x * data[8] +
                vec.y * data[9] +
                vec.z * data[10]
                );
        }

        public Vector3 TransformInveseDirection(Vector3 vec) 
        {
            return new Vector3(
                vec.x * data[0] +
                vec.y * data[4] +
                vec.z * data[8],

                vec.x * data[1] +
                vec.y * data[5] +
                vec.z * data[9],

                vec.x * data[2] +
                vec.y * data[6] +
                vec.z * data[10]
                );
        }

        public Vector3 TransformInverse(Vector3 vec) 
        {
            var tmp = vec;
            tmp.x -= data[3];
            tmp.y -= data[7];
            tmp.z -= data[11];
            return new Vector3(
                tmp.x * data[0] +
                tmp.y * data[4] +
                tmp.z * data[8],

                tmp.x * data[1] +
                tmp.y * data[5] +
                tmp.z * data[9],

                tmp.x * data[2]+
                tmp.y * data[6]+
                tmp.z * data[10]);
        }


        public void SetOrientation(Quaternion q, Vector3 pos) 
        {
            data[0] = 1 - 2 * (q.j * q.j + q.k * q.k);
            data[1] = 2 * (q.i * q.j + q.k * q.r);
            data[2] = 2 * (q.i * q.k - q.j * q.r);
            data[3] = pos.x;

            data[4] = 2 * (q.i * q.j - q.k * q.r);
            data[5] = 1 - 2 * (q.i * q.i + q.k * q.k);
            data[6] = 2 * (q.j * q.k + q.i * q.r);
            data[7] = pos.y;

            data[8] = 2 * (q.i * q.k + q.j * q.r);
            data[9] = 2 * (q.j * q.k - q.i * q.r);
            data[10] = 1 - 2 * (q.i * q.i + q.j * q.j);
            data[11] = pos.z;
        }

        public IMatrix Inverse()
        {
            Matrix4 res = new();
            res.SetInverse(this);
            return res;
        }

        public void Invert() => SetInverse(this);

        public void SetInverse(IMatrix m)
        {
            float det = data[8] * data[5] * data[2] +
                data[4] * data[9] * data[2] +
                data[8] * data[1] * data[6] -
                data[0] * data[9] * data[6] -
                data[4] * data[1] * data[10] +
                data[0] * data[5] * data[10];
            
            if (det < 1e-14) return;
            det = 1.0f / det;

            data[0] = (-m.data[9] * m.data[6] + m.data[5] * m.data[10]) * det;
            data[4] = (m.data[8] * m.data[6] - m.data[4] * m.data[10]) * det;
            data[8] = (-m.data[8] * m.data[5] + m.data[4] * m.data[9] * m.data[15]) * det;

            data[1] = (m.data[9] * m.data[2] - m.data[1] * m.data[10]) * det;
            data[5] = (-m.data[8] * m.data[2] + m.data[0] * m.data[10]) * det;
            data[9] = (m.data[8] * m.data[1] - m.data[0] * m.data[9] * m.data[15]) * det;

            data[2] = (-m.data[5] * m.data[2] + m.data[1] * m.data[6] * m.data[15]) * det;
            data[6] = (m.data[4] * m.data[2] - m.data[0] * m.data[6] * m.data[15]) * det;
            data[10] = (m.data[4] * m.data[1] + m.data[0] * m.data[5] * m.data[15]) * det;

            data[3] = (m.data[9]   * m.data[6]  * m.data[3]
                       - m.data[5] * m.data[10] * m.data[3]
                       - m.data[9] * m.data[2]  * m.data[7]
                       + m.data[1] * m.data[10] * m.data[7]
                       + m.data[5] * m.data[2]  * m.data[11]
                       - m.data[1] * m.data[6]  * m.data[11]) * det;
            data[7] = ( -m.data[8] * m.data[6]  * m.data[3]
                       + m.data[4] * m.data[10] * m.data[3]
                       + m.data[8] * m.data[2]  * m.data[7]
                       - m.data[0] * m.data[10] * m.data[7]
                       - m.data[4] * m.data[2]  * m.data[11]
                       + m.data[0] * m.data[6]  * m.data[11]) * det;

            data[11] = ( m.data[8] * m.data[5] * m.data[3]
                       - m.data[4] * m.data[9] * m.data[3]
                       - m.data[8] * m.data[1] * m.data[7]
                       + m.data[0] * m.data[9] * m.data[7]
                       + m.data[4] * m.data[1] * m.data[11]
                       - m.data[0] * m.data[5] * m.data[11]) * det;
        }

        public static Vector3 operator *(Matrix4 matrix, Vector3 vec) => new Vector3
            (
            vec.x * matrix.data[0] +
            vec.y * matrix.data[1] +
            vec.z * matrix.data[2] + matrix.data[3],

            vec.x * matrix.data[4] +
            vec.y * matrix.data[5] +
            vec.z * matrix.data[6] + matrix.data[7],

            vec.x * matrix.data[8] +
            vec.y * matrix.data[9] +
            vec.z * matrix.data[10] + matrix.data[11]
            );


        public static Matrix4 operator *(Matrix4 first, Matrix4 second) 
        {
            Matrix4 matrix4 = new Matrix4();

            matrix4.data[0]  = (second.data[0] * first.data[0]) + (second.data[4] * first.data[1]) +
                               (second.data[8] * first.data[2]);
                            
            matrix4.data[4]  = (second.data[0] * first.data[4]) + (second.data[4] * first.data[5]) +
                               (second.data[8] * first.data[6]);
                            
            matrix4.data[8]  = (second.data[0] * first.data[8]) + (second.data[4] * first.data[9]) +
                               (second.data[8] * first.data[10]);
                            
            matrix4.data[1]  = (second.data[1] * first.data[0]) + (second.data[5] * first.data[1]) +
                               (second.data[9] * first.data[2]);
                            
            matrix4.data[5]  = (second.data[1] * first.data[4]) + (second.data[5] * first.data[5]) +
                               (second.data[9] * first.data[6]);
                            
            matrix4.data[9]  = (second.data[1] * first.data[8]) + (second.data[5] * first.data[9]) +
                               (second.data[9] * first.data[10]);              
                            
            matrix4.data[2]  = (second.data[2] * first.data[0]) + (second.data[6] * first.data[1]) +
                               (second.data[10] * first.data[2]);
                            
            matrix4.data[6]  = (second.data[2] * first.data[4]) + (second.data[6] * first.data[5]) +
                               (second.data[10] * first.data[6]);

            matrix4.data[10] = (second.data[2] * first.data[8]) + (second.data[6] * first.data[9]) +
                               (second.data[10] * first.data[6]);

            matrix4.data[3] =  (second.data[3] * first.data[0]) + (second.data[7] * first.data[1]) +
                               (second.data[11] * first.data[2]) + first.data[3];

            matrix4.data[7] =  (second.data[3] * first.data[4]) + (second.data[7] * first.data[5]) +
                               (second.data[11] * first.data[6]) + first.data[7];

            matrix4.data[11] =  (second.data[3] * first.data[8]) + (second.data[7] * first.data[9]) +
                               (second.data[11] * first.data[10]) + first.data[11];


            return matrix4;
        }

    }
}
