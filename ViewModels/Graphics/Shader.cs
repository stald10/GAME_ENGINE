using GAMENGINE.Models.Interface;
using GAMENGINE.Models.Interface.Math;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using SixLabors.ImageSharp.ColorProfiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Graphics
{
    public class Shader : IShader, IDisposable
    {

        readonly private GL? gl;

        public Shader(GL openGl)
        {
            this.gl = openGl;
        }


        public uint ID { get; set; }

        public void Compile(string vertexSource, string fragmentSource, string geometrySource)
        {
            uint sVertex, sFragment, gShader = 0;

            sVertex = gl.CreateShader(GLEnum.VertexShader);
            gl.ShaderSource(sVertex, vertexSource);
            gl.CompileShader(sVertex);
            IsCompileErrors(sVertex, "VERTEX");

            sFragment = gl.CreateShader(GLEnum.FragmentShader);
            gl.ShaderSource(sFragment, fragmentSource);
            gl.CompileShader(sFragment);
            IsCompileErrors(sFragment, "FRAGMENT");

            if (!string.IsNullOrEmpty(geometrySource)) 
            {
                gShader = gl.CreateShader(GLEnum.GeometryShader);
                gl.ShaderSource(gShader, geometrySource);
                gl.CompileShader(gShader);
                IsCompileErrors(gShader, "GEOMETRY");
            }

            ID = gl.CreateProgram();
            gl.AttachShader(ID, sVertex);
            gl.AttachShader(ID, sFragment);
            if (!string.IsNullOrEmpty(geometrySource)) gl.AttachShader(ID, gShader);
            gl.LinkProgram(ID);
            IsCompileErrors(ID, "PROGRAM");
            gl.DeleteShader(sVertex);
            gl.DeleteShader(sFragment);
            if (!string.IsNullOrEmpty(geometrySource)) gl.DeleteShader(gShader);
        }

        public void Dispose()
        {
            gl.DeleteProgram(ID);
        }

        public void IsCompileErrors(uint obj, string type)
        {
            string infoLog;
            if (type != "PROGRAM")
            {
                gl.GetShader(obj, GLEnum.CompileStatus, out int succes);
                gl.GetShaderInfoLog(obj, out infoLog);
                if (succes == 0 || !string.IsNullOrEmpty(infoLog))
                    Console.WriteLine($"ОШИБКА| ТИП - ШЕЙДЕР/КОМПИЛЯИЯ. ГДЕ ПРОИЗОШЛО:{type} \n {infoLog}");
            }
            else 
            {
                gl.GetProgram(obj, GLEnum.LinkStatus, out int success);
                gl.GetShaderInfoLog(obj, out infoLog);
                if (success == 0 || !string.IsNullOrEmpty(infoLog))
                    Console.WriteLine($"ОШИБКА| ТИП - ШЕЙДЕР/ЛИНКОВКА. ГДЕ ПРОИЗОШЛО:{type} \n {infoLog}");
            }
        }

        public void SetFloat(string name, float value, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform1(gl.GetUniformLocation(ID,name),value);

        }

        public void SetInteger(string name, int value, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform1(gl.GetUniformLocation(ID, name), value);
        }

        public void SetMatrix4(string name, Matrix4X4<float> matrix, bool useShader = false)
        {


            Span<float> matrixArr = new float[] {
                matrix.M11, matrix.M12, matrix.M13, matrix.M14,
                matrix.M21, matrix.M22, matrix.M23, matrix.M24,
                matrix.M31, matrix.M32, matrix.M33, matrix.M34,
                matrix.M41, matrix.M42, matrix.M43, matrix.M44
            };

            //Span<float> mat = matrix.data;
            if (useShader) Use();
            //ReadOnlySpan<Matrix4X4<float>> matrixSpan = System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan(ref matrix, 1);
            //ReadOnlySpan<float> floatSpan = System.Runtime.InteropServices.MemoryMarshal.Cast<Matrix4X4<float>, float>(matrixSpan);

            gl.UniformMatrix4(gl.GetUniformLocation(ID, name), 1, false, matrixArr);


        }

        public void SetVector2f(string name, float x, float y, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform2(gl.GetUniformLocation(ID, name),x,y);
        }

        public void SetVector2f(string name, Vector2D<float> value, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform2(gl.GetUniformLocation(ID, name), value.X, value.Y);
        }

        public void SetVector3f(string name, float x, float y, float z, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform3(gl.GetUniformLocation(ID,name), x,y,z);
        }

        public void SetVector3f(string name, Vector3D<float> value, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform3(gl.GetUniformLocation(ID, name), value.X, value.Y, value.Z);
        }

        public void SetVector4f(string name, float x, float y, float z, float w, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform4(gl.GetUniformLocation(ID, name), x, y, z,w);
        }

        public void SetVector4f(string name, Vector4D<float> value, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform4(gl.GetUniformLocation(ID, name), value.X, value.Y, value.Z, value.W);
        }

        public IShader Use()
        {
            gl.UseProgram(ID);
            return this;
        }
    }
}
