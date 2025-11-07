using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaDataBaseFirstComputerSystem.ViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(this);
    }
}