using System;
using System.Drawing;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using GAMENGINE.ViewModels.Manager;
using Avalonia.Threading;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using GAMENGINE.ViewModels.Graphics;


namespace GAMENGINE.ViewModels
{
    public class SilkWindow : OpenGlControlBase
    {
        private GL Gl;
        private GAMENGINE.ViewModels.Graphics.Shader Shader;
        private Texture2D Texture;

        private SpriteRender Renderer;

        private static readonly string VertexShaderSource = @"
        #version 330 core
        layout (location = 0) in vec4 vertex; // <vec2 position, vec2 texCoords>
        
        out vec2 TexCoords;
        
        uniform mat4 model;
        uniform mat4 projection;
        
        void main()
        {
            TexCoords = vertex.zw;
            gl_Position = projection * model * vec4(vertex.xy, 0.0, 1.0);
        }
        ";

        
        private static readonly string FragmentShaderSource = @"
        #version 330 core
        in vec2 TexCoords;
        out vec4 color;
        
        uniform sampler2D image;
        uniform vec3 spriteColor;
        
        void main()
        {    
            color = vec4(spriteColor, 1.0) * texture(image, TexCoords);
        }  
        ";

        private static readonly float[] Vertices =
        {
            //X    Y      Z
             0.5f,  0.5f, 0.0f,
             0.5f, -0.5f, 0.0f,
            -0.5f, -0.5f, 0.0f,
            -0.5f,  0.5f, 0.5f
        };

        private static readonly uint[] Indices =
        {
            0, 1, 3,
            1, 2, 3
        };

        protected override void OnOpenGlInit(GlInterface gl)
        {
            base.OnOpenGlInit(gl);
            Gl = GL.GetApi(gl.GetProcAddress);

            Shader =  ResourceManager.LoadShader("VertexShaderSource.vert", "FragmentShaderSource.frag", string.Empty, "sprite", Gl);

            ResourceManager.GetShader("sprite").Use().SetInteger("image", 0);


            Renderer = new SpriteRender(ResourceManager.GetShader("sprite"), Gl);

            Texture = ResourceManager.LoadTexture("favicon.jpg", false, "face", Gl);


        }

        protected override void OnOpenGlDeinit(GlInterface gl)
        {
            Renderer.Dispose();
            base.OnOpenGlDeinit(gl);
        }

        protected override unsafe void OnOpenGlRender(GlInterface gl, int fb)
        {
            double scaling = VisualRoot?.RenderScaling ?? 1.0;
            int pixelWidth = (int)(Bounds.Width * scaling);
            int pixelHeight = (int)(Bounds.Height * scaling);

            
            if (pixelWidth <= 0 || pixelHeight <= 0) return;

            Gl.ClearColor(Color.OrangeRed);
            Gl.Clear((uint)(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit));
            Gl.Disable(EnableCap.DepthTest); 

            Gl.Viewport(0, 0, (uint)pixelWidth, (uint)pixelHeight);

            Matrix4X4<float> projection = Matrix4X4.CreateOrthographicOffCenter(
    0.0f, (float)Bounds.Width, (float)Bounds.Height, 0.0f, -1.0f, 1.0f
);

            var currentShader = ResourceManager.GetShader("sprite");
            currentShader.Use();
            currentShader.SetMatrix4("projection", projection);


            Renderer.DrawSprite(
                ResourceManager.GetTexture("face"), 
                new Vector2D<float> (200.0f, 200.0f),
                new Vector2D<float> (300.0f,400.0f),
                45.0f,
                new Vector3D<float> (1.0f,1.0f,1.0f));

            //Dispatcher.UIThread.Post(RequestNextFrameRendering, DispatcherPriority.Background);
            RequestNextFrameRendering();
        }



    }
}
