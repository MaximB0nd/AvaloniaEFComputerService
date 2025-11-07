using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.ViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views;

public partial class SparePartCreateWindow : Window
{
    public SparePartCreateWindow()
    {
        InitializeComponent();
        DataContext = new SparePartCreateViewModel(this);
    }
}