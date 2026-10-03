using GAMENGINE.Models.Interface;
using GAMENGINE.Models.Interface.Math;
using Silk.NET.OpenGL;
using SixLabors.ImageSharp.ColorProfiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Graphics
{
    public class Shader : IShader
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

        public void IsCompileErrors(uint obj, string type)
        {
            string infoLog;
            if (type != "PROGRAM")
            {
                gl.GetShader(obj, GLEnum.CompileStatus);
                gl.GetShaderInfoLog(obj, out infoLog);
                if (string.IsNullOrEmpty(infoLog))
                    Console.WriteLine($"ОШИБКА| ТИП - ШЕЙДЕР/КОМПИЛЯИЯ. ГДЕ ПРОИЗОШЛО:{type} \n {infoLog}");
            }
            else 
            {
                gl.GetProgram(obj, GLEnum.LinkStatus);
                gl.GetShaderInfoLog(obj, out infoLog);
                if (string.IsNullOrEmpty(infoLog))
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

        public void SetMatrix4(string name, IMatrix matrix, bool useShader = false)
        {
            Span<float> mat = matrix.data;
            if (useShader) Use();
            gl.UniformMatrix4(gl.GetUniformLocation(ID, name), 1, false, mat);
        }

        public void SetVector2f(string name, float x, float y, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform2(gl.GetUniformLocation(ID, name),x,y);
        }

        public void SetVector2f(string name, IVector value, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform2(gl.GetUniformLocation(ID, name), value.x, value.y);
        }

        public void SetVector3f(string name, float x, float y, float z, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform3(gl.GetUniformLocation(ID,name), x,y,z);
        }

        public void SetVector3f(string name, IVector value, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform3(gl.GetUniformLocation(ID, name), value.x, value.y, value.z);
        }

        public void SetVector4f(string name, float x, float y, float z, float w, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform4(gl.GetUniformLocation(ID, name), x, y, z,w);
        }

        public void SetVector4f(string name, IVector value, bool useShader = false)
        {
            if (useShader) Use();
            gl.Uniform4(gl.GetUniformLocation(ID, name), value.x, value.y, value.z, value.pad);
        }

        public IShader Use()
        {
            gl.UseProgram(ID);
            return this;
        }
    }
}
