using GAMENGINE.Models.Interface;
using HarfBuzzSharp;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Graphics
{
    public class Texture2D : ITexture , IDisposable
    {
        readonly private GL? gl;
        private uint _handle;
        public uint Width             { get; set; }
        public uint Height            { get; set; }
        public GLEnum InternalFormat  { get; set; }
        public GLEnum ImageFormat     { get; set; }
        public GLEnum WrapS           { get; set; }
        public GLEnum WrapT           { get; set; }
        public GLEnum FilterMin       { get; set; }
        public GLEnum FilterMax       { get; set; }
        public uint ID { get => _handle; }

        public   Texture2D(GL openGl) 
        {
            this.gl = openGl;
            
            this.Width = 0;
            this.Height = 0;

            this.InternalFormat = GLEnum.Rgb;
            this.ImageFormat = GLEnum.Rgb;
            
            this.WrapS = GLEnum.Repeat;
            this.WrapT = GLEnum.Repeat;
            
            this.FilterMin = GLEnum.Linear;
            this.FilterMax = GLEnum.Linear;

            gl.GenTextures(1, out _handle);
        }




        public void Bind()
        {
            gl!.BindTexture(GLEnum.Texture2D, ID);
        }

        public void Generate(uint width, uint height, byte[] data)
        {
            Width = width;
            Height = height;

            gl.BindTexture(GLEnum.Texture2D, ID);
            gl.PixelStore(GLEnum.UnpackAlignment, 1);
            gl.TexImage2D(GLEnum.Texture2D, 0, (int)InternalFormat, width, height, 0, ImageFormat, GLEnum.UnsignedByte, data);
            gl.TexParameter(GLEnum.Texture2D, GLEnum.TextureWrapS, (int)WrapS);
            gl.TexParameter(GLEnum.Texture2D, GLEnum.TextureWrapT, (int)WrapT);
            gl.TexParameter(GLEnum.Texture2D, GLEnum.TextureMinFilter, (int)FilterMin);
            gl.TexParameter(GLEnum.Texture2D, GLEnum.TextureMagFilter, (int)FilterMax);

            gl.BindTexture(GLEnum.Texture2D, 0);
        }

        public void Dispose()
        {
            gl!.DeleteTexture(ID);
        }
    }
}
