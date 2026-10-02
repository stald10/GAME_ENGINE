using Silk.NET.GLFW;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using Silk.NET.Windowing.Glfw;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Graphics.OpenGL
{
    public class SilkControlOpenGL : IDisposable
    {
        public IWindow _window;
        private GL Gl;

        

        public Glfw? _glfw = null;
        public GlfwNativeWindow? _glfwNativeWindow = null;


        private static uint Vbo;
        private static uint Ebo;
        private static uint Vao;
        private static uint Shader;


        private static readonly string VertexShaderSource = @"
        #version 330 core //Using version GLSL version 3.3
        layout (location = 0) in vec4 vPos;
        
        void main()
        {
            gl_Position = vec4(vPos.x, vPos.y, vPos.z, 1.0);
        }
        ";

        
        private static readonly string FragmentShaderSource = @"
        #version 330 core
        out vec4 FragColor;

        void main()
        {
            FragColor = vec4(1.0f, 0.5f, 0.2f, 1.0f);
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

        public unsafe SilkControlOpenGL()
        {
            var options = WindowOptions.Default;
            options.ShouldSwapAutomatically = true;
            options.IsVisible = false;
            options.WindowClass = "SilkHost";
            options.WindowBorder = WindowBorder.Hidden;


            _window = Window.Create(options);
            _glfw = GlfwWindowing.GetExistingApi(_window);

            

            _window.Resize += OnResize;
            _window.Initialize();

            _glfwNativeWindow = new GlfwNativeWindow(_glfw, (WindowHandle*)_window.Handle);

            Gl = GL.GetApi(_window);

            

            Vao = Gl.GenVertexArray();
            Gl.BindVertexArray(Vao);

            Vbo = Gl.GenBuffer(); 
            Gl.BindBuffer(BufferTargetARB.ArrayBuffer, Vbo); 
            fixed (void* v = &Vertices[0])
            {
                Gl.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(Vertices.Length * sizeof(uint)), v, BufferUsageARB.StaticDraw); 
            }

            Ebo = Gl.GenBuffer(); 
            Gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, Ebo);
            fixed (void* i = &Indices[0])
            {
                Gl.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)(Indices.Length * sizeof(uint)), i, BufferUsageARB.StaticDraw);
            }

            uint vertexShader = Gl.CreateShader(ShaderType.VertexShader);
            Gl.ShaderSource(vertexShader, VertexShaderSource);
            Gl.CompileShader(vertexShader);

            string infoLog = Gl.GetShaderInfoLog(vertexShader);
            if (!string.IsNullOrWhiteSpace(infoLog))
            {
                Console.WriteLine($"Error compiling vertex shader {infoLog}");
            }

            uint fragmentShader = Gl.CreateShader(ShaderType.FragmentShader);
            Gl.ShaderSource(fragmentShader, FragmentShaderSource);
            Gl.CompileShader(fragmentShader);

            infoLog = Gl.GetShaderInfoLog(fragmentShader);
            if (!string.IsNullOrWhiteSpace(infoLog))
            {
                Console.WriteLine($"Error compiling fragment shader {infoLog}");
            }

            Shader = Gl.CreateProgram();
            Gl.AttachShader(Shader, vertexShader);
            Gl.AttachShader(Shader, fragmentShader);
            Gl.LinkProgram(Shader);

            Gl.GetProgram(Shader, GLEnum.LinkStatus, out var status);
            if (status == 0)
            {
                Console.WriteLine($"Error linking shader {Gl.GetProgramInfoLog(Shader)}");
            }

            Gl.DetachShader(Shader, vertexShader);
            Gl.DetachShader(Shader, fragmentShader);
            Gl.DeleteShader(vertexShader);
            Gl.DeleteShader(fragmentShader);
            Gl.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), null);
            Gl.EnableVertexAttribArray(0);
        }

        public unsafe void Render()
        {

            Gl.Clear((uint)ClearBufferMask.ColorBufferBit);
            Gl.BindVertexArray(Vao);
            Gl.UseProgram(Shader);
            Gl.DrawElements(PrimitiveType.Triangles, (uint)Indices.Length, DrawElementsType.UnsignedInt, null);
            _window.DoEvents();
            _window.SwapBuffers();
        }

        public void OnResize(Vector2D<int> newSize)
        {
            Gl.Viewport(0, 0, (uint)newSize.X, (uint)newSize.Y);
        }

        public void Dispose()
        {
            Gl?.Dispose();
            _window?.Dispose();
        }
    }
}
