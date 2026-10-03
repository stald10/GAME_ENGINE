using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using GAMENGINE.ViewModels.Graphics.DirectX;
using GAMENGINE.ViewModels.Graphics.OpenGL;
using Silk.NET.Direct3D11;
using Silk.NET.OpenGL;
using System;

namespace GAMENGINE.Views
{

    public partial class MainWindow : Window
    {
        private SilkHostDirectX _silkHostDirectX;
        private IDisposable _renderTimerDirectX;

        private SilkHostOpenGL _silkHostOpenGL;
        private IDisposable _renderTimerOpenGL;

        public MainWindow()
        {
            InitializeComponent();

            //_silkHostDirectX = new SilkHostDirectX();
            //_renderTimerDirectX = DispatcherTimer.Run(() =>
            //{
            //    _silkHostDirectX.Render();
            //    return true;
            //}, TimeSpan.FromSeconds(1.0 / 60.0));

            //MyContentControlDirectX.Content = _silkHostDirectX;

            _silkHostOpenGL = new SilkHostOpenGL();
            _renderTimerOpenGL = DispatcherTimer.Run(() =>
            {
                _silkHostOpenGL.Render();
                return true;
            }, TimeSpan.FromSeconds(1.0 / 60.0));

            MyContentControlOpenGL.Content = _silkHostOpenGL;

        }


        protected override void OnClosed(EventArgs e)
        {
            _renderTimerDirectX?.Dispose();
            base.OnClosed(e);
        }

        private void MyContentControlDirectX_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
        {

        }
    }
}