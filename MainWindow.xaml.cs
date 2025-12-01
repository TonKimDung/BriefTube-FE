using FoodReview.Models;
using FoodReview.ViewModels;
using Microsoft.Web.WebView2.Wpf;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FoodReview
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is ShortVideo v)
            {
                (DataContext as MainViewModel).SelectedVideo = v;
            }
        }
        private void OnVideoClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is ShortVideo video)
            {
                if (DataContext is MainViewModel vm)
                {
                    vm.SelectedVideo = video;
                }
            }
        }

    }
}