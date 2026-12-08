using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.OpenGL;
using Avalonia.OpenGL.Controls;
using Avalonia.Threading;
using GAMENGINE.Models.PhysModel;
using GAMENGINE.ViewModels.Graphics;
using GAMENGINE.ViewModels.Manager;
using GAMENGINE.ViewModels.Object.Prefabs;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using System;
using System.Collections.Generic;
using System.Drawing;


namespace GAMENGINE.ViewModels
{
    public class SilkWindow : OpenGlControlBase
    {
        private GL Gl;
        private GAMENGINE.ViewModels.Graphics.Shader Shader;
        private Texture2D Texture;

        private Player Player;

        private SpriteRender Renderer;
        private BulletManager _bulletManager;


        private readonly HashSet<PhysicalKey> _pressedKeys = new();

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);

            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel != null)
            {
                topLevel.KeyDown += (s, args) => _pressedKeys.Add(args.PhysicalKey);
                topLevel.KeyUp += (s, args) => _pressedKeys.Remove(args.PhysicalKey);
            }
        }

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

            Matrix4X4<float> projection = Matrix4X4.CreateOrthographicOffCenter(
                0.0f, 
                (float)Bounds.Width, 
                (float)Bounds.Height, 
                0.0f, 
                -1.0f, 
                1.0f
                );

            ResourceManager.GetShader("sprite").Use().SetMatrix4("projection", projection);


            Renderer = new SpriteRender(ResourceManager.GetShader("sprite"), Gl);

            Texture = ResourceManager.LoadTexture("favicon.jpg", false, "face", Gl);
            Texture = ResourceManager.LoadTexture("Player1.png", true, "player", Gl);

            Player = new(Gl);

            Player.Sprite = ResourceManager.GetTexture("player");
            Player.Position = new Vector2D<float>(400.0f, 200.0f);
            Player.Size = new Vector2D<float>(50.0f, 100.0f);
            Player.Rotation = 0f;
            Player.IsSolid = true;

            _bulletManager = new BulletManager
            {
                Sprite = ResourceManager.GetTexture("face"), 
                Offset = new Vector2D<float>((float)Bounds.Width / 2f, (float)Bounds.Height / 2f)
            };



        }

        protected override void OnOpenGlDeinit(GlInterface gl)
        {
            Renderer.Dispose();
            ResourceManager.Clear(Gl);
            base.OnOpenGlDeinit(gl);
        }

        protected override unsafe void OnOpenGlRender(GlInterface gl, int fb)
        {
            Gl.ClearColor(Color.OrangeRed);
            Gl.Clear((uint)(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit));
            Gl.Disable(EnableCap.DepthTest); 

            Gl.Viewport(0, 0, (uint)Bounds.Width, (uint)Bounds.Height);


            Renderer.DrawSprite(
                ResourceManager.GetTexture("face"), 
                new Vector2D<float> (200.0f, 200.0f),
                new Vector2D<float> (100.0f,100.0f),
                90.0f,
                new Vector3D<float> (1.0f,1.0f,1.0f));
            //Renderer.DrawSprite(
            //    ResourceManager.GetTexture("b1"), 
            //    new Vector2D<float> (400.0f, 200.0f),
            //    new Vector2D<float> (50.0f,50.0f),
            //    0f,
            //    new Vector3D<float> (1.0f,1.0f,1.0f));


            foreach (var key in _pressedKeys) {
                if (Player.Position.X < 0) Player.Position = new Vector2D<float>(0,Player.Position.Y);
                if (Player.Position.X > Bounds.Width - 50) Player.Position = new Vector2D<float>((float)(Bounds.Width - 50), Player.Position.Y);
                if (Player.Position.Y < 0) Player.Position = new Vector2D<float>(Player.Position.X, 0);
                if (Player.Position.Y > Bounds.Height - 70) Player.Position = new Vector2D<float>(Player.Position.X, (float)(Bounds.Height - 70));
               
                Player.Move(key, 0.1f);
            }
            _bulletManager.Offset = new Vector2D<float>((float)Bounds.Width / 2f, (float)Bounds.Height / 2f);
            _bulletManager.Update();

            foreach (var bullet in _bulletManager.bulletArray)
            {
                Renderer.DrawSprite(
                    _bulletManager.Sprite,
                    bullet.Position,
                    new Vector2D<float>(16f, 16f), 
                    bullet.angle,                  
                    new Vector3D<float>(1.0f, 1.0f, 1.0f)
                );
            }


            Player.Draw(Renderer);

            Dispatcher.UIThread.Post(RequestNextFrameRendering, DispatcherPriority.Background);
            //RequestNextFrameRendering();
        }



    }
}
