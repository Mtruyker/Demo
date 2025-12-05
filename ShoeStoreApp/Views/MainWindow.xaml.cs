using System.Windows;
using ShoeStoreApp.ViewModels;

namespace ShoeStoreApp.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(string userRole)
        {
            InitializeComponent();
            this.DataContext = new MainViewModel(userRole);
        }
    }
}
