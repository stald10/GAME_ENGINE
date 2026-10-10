using GAMENGINE.Models.Interface.Math;
using GAMENGINE.Models.MathModel;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Graphics
{
    public class SpriteRender : IDisposable
    {
        private Shader _shader;
        private uint VBO;
        private uint VertexArrayObject;

        GL _gl;

        public SpriteRender(Shader shade, GL gl) 
        {
            _shader = shade;
            _gl = gl;
            InitRenderData();
        }

        public void InitRenderData() {

            float[] vertices = {
    0.0f, 1.0f, 0.0f, 1.0f, // Лево низ
    1.0f, 0.0f, 1.0f, 0.0f, // Право верх
    0.0f, 0.0f, 0.0f, 0.0f, // Лево верх

    0.0f, 1.0f, 0.0f, 1.0f, // Лево низ
    1.0f, 1.0f, 1.0f, 1.0f, // Право низ
    1.0f, 0.0f, 1.0f, 0.0f  // Право верх
              };


            VBO = _gl.GenBuffer();
            VertexArrayObject = _gl.GenVertexArray();

            //_gl.GenVertexArrays(1, out VBO);
            //_gl.GenBuffers(1, out _VBO);

            _gl.BindBuffer(GLEnum.ArrayBuffer, VBO);
            _gl.BufferData<float>(GLEnum.ArrayBuffer, vertices, BufferUsageARB.StaticDraw);

            _gl.BindVertexArray(VertexArrayObject);
            _gl.EnableVertexAttribArray(0);


            unsafe 
            {
                _gl.VertexAttribPointer(0, 4, GLEnum.Float, false, 4*sizeof(float), null);
            }

            _gl.BindBuffer(GLEnum.ArrayBuffer, 0);
            _gl.BindVertexArray(0);



        }

        public void DrawSprite(Texture2D texture, Vector2D<float> pos, Vector2D<float> size, float rotate, Vector3D<float> color) 
        {
            _shader.Use();
            Matrix4X4<float> model = Matrix4X4<float>.Identity;


            model *= Matrix4X4.CreateScale(size.X, size.Y, 1.0f);


            model *= Matrix4X4.CreateTranslation(-0.5f * size.X, -0.5f * size.Y, 0.0f);


            model *= Matrix4X4.CreateFromAxisAngle(new Vector3D<float>(0.0f, 0.0f, 1.0f), Scalar.DegreesToRadians(rotate));

            model *= Matrix4X4.CreateTranslation(0.5f * size.X, 0.5f * size.Y, 0.0f);

            model *= Matrix4X4.CreateTranslation(pos.X, pos.Y, 0.0f);

            _shader.SetMatrix4("model", model);
            _shader.SetVector3f("spriteColor", color);

            _gl.ActiveTexture(GLEnum.Texture0);
            texture.Bind();

            _gl.BindVertexArray(VertexArrayObject);
            _gl.DrawArrays(GLEnum.Triangles, 0, 6);
            _gl.BindVertexArray(0);


        }

        public void Dispose()
        {
            _shader.Dispose();
            _gl.DeleteVertexArrays(1, ref VertexArrayObject);
            _gl.DeleteBuffers(1, ref VBO);
        }
    }
}
