using Avalonia.Platform;
using GAMENGINE.ViewModels.Graphics;
using Silk.NET.OpenGL;
using StbImageSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GAMENGINE.ViewModels.Manager
{
    static public class ResourceManager
    {
        static Dictionary<string, GAMENGINE.ViewModels.Graphics.Shader> Shaders = new();
        static Dictionary<string, Texture2D> Textures = new();

        private static Graphics.Shader LoadShaderFromUri(Uri vShaderUri, Uri fShaderUri, Uri? gShaderUri, GL gl)
        {
            string vertexCode = string.Empty ;
            string fragmentCode = string.Empty;
            string? geometryCode = null;

            try
            {
                vertexCode = ReadTextFromUri(vShaderUri);
                fragmentCode = ReadTextFromUri(fShaderUri);
                if (gShaderUri != null)
                {
                    geometryCode = ReadTextFromUri(gShaderUri);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ОШИБКА|ШЕЙДЕР: Чтение из Uri ({ex.Message})");
                throw;
            }

            GAMENGINE.ViewModels.Graphics.Shader shader = new(gl);
            shader.Compile(vertexCode, fragmentCode, geometryCode);
            return shader;

        }

        private static string ReadTextFromUri(Uri uri)
        {
            using Stream stream = AssetLoader.Open(uri);
            using StreamReader reader = new(stream, Encoding.UTF8, true);
            return reader.ReadToEnd().Trim('\uFEFF', '\u200B');
        }

        private static Texture2D LoadTextureFromUri(Uri fileUri, bool alpha, GL gl)
        {
            Texture2D texture = new(gl);
            ImageResult image;
            Stream imageCode = AssetLoader.Open((fileUri));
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


            texture.Generate((uint)(image.Width), (uint)(image.Height), image.Data);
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


        public static Graphics.Shader LoadShader(Uri vShaderUri, Uri fShaderUri, Uri? gShaderUri, string name, GL gl)
        {
            Shaders[name] = LoadShaderFromUri(vShaderUri, fShaderUri, gShaderUri, gl);
            return Shaders[name];
        }

        public static GAMENGINE.ViewModels.Graphics.Shader GetShader(string name) => Shaders[name];

        public static Texture2D LoadTexture(Uri fileUri, bool alpha, string name, GL gl)
        {
            Textures[name] = LoadTextureFromUri(fileUri, alpha, gl);
            return Textures[name];
        }

        public static Texture2D GetTexture(string name) => Textures[name];


    }
}
