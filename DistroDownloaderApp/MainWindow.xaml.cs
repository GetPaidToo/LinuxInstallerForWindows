using DistroDownloaderApp.ViewModels;

namespace DistroDownloaderApp;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
