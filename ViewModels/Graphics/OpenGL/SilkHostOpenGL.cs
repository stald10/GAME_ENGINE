using Avalonia.Controls;
using Avalonia.Platform;
using Silk.NET.Maths;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAMENGINE.ViewModels.Graphics.OpenGL
{
    public class SilkHostOpenGL : NativeControlHost
    {
        private SilkControlOpenGL _silkControlOpenGL;
        protected override IPlatformHandle CreateNativeControlCore(IPlatformHandle parent)
        {
            var parentHandle = parent.Handle;

            _silkControlOpenGL = new SilkControlOpenGL();

            var childHandle = _silkControlOpenGL._glfwNativeWindow?.Win32?.Hwnd;

            return GetPlatformHandle((nint)childHandle);
        }


        private IPlatformHandle GetPlatformHandle(IntPtr handle)
        {
            if (OperatingSystem.IsWindows())
                return new PlatformHandle(handle, "HWND");
            else if (OperatingSystem.IsLinux())
                return new PlatformHandle(handle, "XID");
            else if (OperatingSystem.IsMacOS())
                return new PlatformHandle(handle, "NSView");
            else
                throw new PlatformNotSupportedException();
        }

        protected override void DestroyNativeControlCore(IPlatformHandle control)
        {
            _silkControlOpenGL?.Dispose();
            base.DestroyNativeControlCore(control);
        }
        protected override void OnSizeChanged(SizeChangedEventArgs e)
        {
            var scaling = TopLevel.GetTopLevel(this).RenderScaling;

            int renderWidth = (int)(Bounds.Width * scaling);
            int renderHeight = (int)(Bounds.Height * scaling);

            if (_silkControlOpenGL != null)
            {
                if (_silkControlOpenGL._window.Size.X != renderWidth || _silkControlOpenGL._window.Size.Y != renderHeight)
                {
                    _silkControlOpenGL._window.Size = new Vector2D<int>(renderWidth, renderHeight);
                }
            }

            base.OnSizeChanged(e);
        }

        public void Render() => _silkControlOpenGL?.Render();

    }
}
