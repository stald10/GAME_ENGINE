using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using GAMENGINE.ViewModels.Graphics;
using Silk.NET.Direct3D11;
using System;

namespace GAMENGINE.Views
{

    public partial class MainWindow : Window
    {
        private SilkHostDirectX _silkHostDirectX;
        private IDisposable _renderTimerDirectX;

        public MainWindow()
        {
            InitializeComponent();

            _silkHostDirectX = new SilkHostDirectX();
            _renderTimerDirectX = DispatcherTimer.Run(() =>
            {
                _silkHostDirectX.Render();
                return true;
            }, TimeSpan.FromSeconds(1.0 / 60.0));

            MyContentControlDirectX.Content = _silkHostDirectX;
        }
        protected override void OnClosed(EventArgs e)
        {
            _renderTimerDirectX?.Dispose();
            base.OnClosed(e);
        }

        protected override void OnOpened(EventArgs e)
        {

            base.OnOpened(e);

            var overlay = new TransparentWindow();

            overlay.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            overlay.Show(this);

        }
    }
}