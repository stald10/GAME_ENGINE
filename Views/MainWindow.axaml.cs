using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using GAMENGINE.ViewModels;
using Silk.NET.Direct3D11;
using Silk.NET.OpenGL;
using System;

namespace GAMENGINE.Views
{

    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
#if DEBUG
            this.AttachDevTools();
#endif

        }
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
        }


        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
    }
}