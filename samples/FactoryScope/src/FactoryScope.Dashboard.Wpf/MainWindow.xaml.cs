using FactoryScope.Application.ViewModels;
using System.Windows;

namespace FactoryScope.Dashboard.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = App.Services.GetService(typeof(DashboardViewModel)) as DashboardViewModel;
    }
}
