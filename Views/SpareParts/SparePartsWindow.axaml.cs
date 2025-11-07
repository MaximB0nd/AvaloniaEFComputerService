using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.ViewModels;
using AvaloniaDataBaseFirstComputerSystem;

namespace AvaloniaDataBaseFirstComputerSystem.Views;

public partial class SparePartsWindow : Window
{
    public SparePartsWindow()
    {
        InitializeComponent();
        DataContext = new SparePartsViewModel(this);
    }
}