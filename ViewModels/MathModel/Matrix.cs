using GAMENGINE.Models.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.MathModel
{
    public class Matrix3 : IMatrix
    {
        float[] _data = new float[9];
        public Span<float> data { get { return _data; } set => _data = value.ToArray(); }

        public static Matrix3 operator *(Matrix3 first, Matrix3 second) 
        {
            Matrix3 matrix = new Matrix3();

            matrix.data[0] = first.data[0] * second.data[0] + first.data[1] * second.data[3] + first.data[2] * second.data[6];

            matrix.data[1] = first.data[0] * second.data[1] + first.data[1] * second.data[4] + first.data[2] * second.data[7];

            matrix.data[2] = first.data[0] * second.data[2] + first.data[1] * second.data[5] + first.data[2] * second.data[8];


            matrix.data[3] = first.data[0] * second.data[0] + first.data[1] * second.data[3] + first.data[2] * second.data[6];

            matrix.data[4] = first.data[0] * second.data[0] + first.data[1] * second.data[3] + first.data[2] * second.data[6];

            matrix.data[5] = first.data[0] * second.data[0] + first.data[1] * second.data[3] + first.data[2] * second.data[6];


            matrix.data[6] = first.data[0] * second.data[0] + first.data[1] * second.data[3] + first.data[2] * second.data[6];

            matrix.data[7] = first.data[0] * second.data[0] + first.data[1] * second.data[3] + first.data[2] * second.data[6];
            matrix.data[7] = first.data[0] * second.data[0] + first.data[1] * second.data[3] + first.data[2] * second.data[6];



        }
        

    }
    public class Matrix4 : IMatrix
    {
        float[] _data = new float[16];
        public Span<float> data { get { return _data; } set => _data = value.ToArray(); }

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
    }
}
