using GAMENGINE.Models.Interface.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.Models.Interface
{
    public interface IShader
    {
        uint ID { get; set; }

        IShader Use();

        void Compile(string vertexSource, string fragmentSource, string geometrySource);

        void SetFloat(string name, float value, bool useShader = false);
        void SetInteger(string name, int value, bool useShader = false);
        void SetVector2f(string name, float x, float y, bool useShader = false);
        void SetVector2f(string name, IVector value, bool useShader = false);

        void SetVector3f(string name, float x, float y, float z, bool useShader = false);
        void SetVector3f(string name, IVector value, bool useShader = false);

        void SetVector4f(string name, float x, float y, float z, float w,bool useShader = false);
        void SetVector4f(string name, IVector value, bool useShader = false);

        void SetMatrix4(string name, IMatrix matrix, bool useShader = false);

        void IsCompileErrors(uint obj, string type);

    }
}
