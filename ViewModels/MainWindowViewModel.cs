using Avalonia.Media.Imaging;

namespace GAMENGINE.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public string Greeting { get; } = "Welcome to Avalonia!";
        public string Back { get; } = "Assets/Background.png";
        public Bitmap? ImageBackground { get; } = ImageHelper.LoadFromResource(new System.Uri("avares://GAMENGINE/Assets/Background.png"));
        public Bitmap? ImageWindowRama { get; } = ImageHelper.LoadFromResource(new System.Uri("avares://GAMENGINE/Assets/WindowRama.png"));

        public MainWindowViewModel() { }
    }
}
