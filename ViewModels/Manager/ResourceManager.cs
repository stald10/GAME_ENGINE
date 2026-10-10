using GAMENGINE.ViewModels.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using Silk.NET.OpenGL;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StbImageSharp;


namespace GAMENGINE.ViewModels.Manager
{
    static public class ResourceManager
    {
        static Dictionary<string, GAMENGINE.ViewModels.Graphics.Shader> Shaders = new();
        static Dictionary<string, Texture2D> Textures = new();

        private static  GAMENGINE.ViewModels.Graphics.Shader LoadShaderFromFile(string vShaderFile, string fShaderFile, string gShaderFile, GL gl)
        {
            string vertexCode = string.Empty ;
            string fragmentCode = string.Empty;
            string? geometryCode = null;

            try
            {
                vertexCode =  File.ReadAllText(vShaderFile, Encoding.UTF8);
                fragmentCode =  File.ReadAllText(fShaderFile, Encoding.UTF8);
                if (!string.IsNullOrEmpty(gShaderFile)) 
                {
                    geometryCode =  File.ReadAllText(gShaderFile, Encoding.UTF8);
                }
            }
            catch (Exception) 
            {
                Console.WriteLine("ОШИБКА|ШЕЙДЕР: Чтение файлов");
            }

            GAMENGINE.ViewModels.Graphics.Shader shader = new(gl);
            shader.Compile(vertexCode, fragmentCode, geometryCode);
            return shader;

        }

        private static Texture2D LoadTextureFromFile(string file, bool alpha, GL gl) 
        {
            Texture2D texture = new(gl);
            ImageResult image;
            Stream imageCode = File.OpenRead(file);
            if (alpha)
            {
                texture.InternalFormat = GLEnum.Rgba;
                texture.ImageFormat = GLEnum.Rgba;
                image = ImageResult.FromStream(imageCode, ColorComponents.RedGreenBlueAlpha);
            }
            else
            {
                texture.InternalFormat = GLEnum.Rgb;
                texture.ImageFormat = GLEnum.Rgb;
                image = ImageResult.FromStream(imageCode, ColorComponents.RedGreenBlue);
            }


            texture.Generate((uint)image.Width, (uint)image.Height, image.Data);
            return texture;

        }

        public static void Clear(GL gl) 
        {
            foreach (var i in Shaders) 
            {
                gl.DeleteProgram(i.Value.ID);
            }
            foreach (var i in Textures) 
            {
                gl.DeleteTextures(1, i.Value.ID);
            }
        }


        public static GAMENGINE.ViewModels.Graphics.Shader LoadShader(string vShaderFile, string fShaderFile, string gShaderFile, string name, GL gl) 
        {
            Shaders[name] = LoadShaderFromFile(vShaderFile, fShaderFile, gShaderFile, gl);
            return Shaders[name];
        }

        public static GAMENGINE.ViewModels.Graphics.Shader GetShader(string name) => Shaders[name];

        public static Texture2D LoadTexture(string file, bool alpha,string name, GL gl) 
        {
            Textures[name] = LoadTextureFromFile(file, alpha, gl);
            return Textures[name];
        }

        public static Texture2D GetTexture(string name) => Textures[name];


    }
}
