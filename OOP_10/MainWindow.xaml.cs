using System.Windows;
using RealEstateAgency.ViewModels;

namespace RealEstateAgency
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}