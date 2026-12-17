using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using R3;

namespace GAMENGINE.ViewModels
{
    public partial class ViewModelBase : IDisposable
    {
        protected CompositeDisposable Disposables { get; } = new();

        public virtual void Dispose()
        {
            Disposables.Dispose();
        }
    }
}
