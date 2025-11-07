using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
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

    private void DataGridDoubleTappedHandler(object? sender, TappedEventArgs e)
    {
        if (DataContext is SparePartsViewModel vm)
        {
            vm.EditSelectedSparePart();
        }
    }
}