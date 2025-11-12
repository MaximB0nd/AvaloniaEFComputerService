using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.ViewModels.FaultTypeViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views.FaultType;

public partial class FaultTypesWindow : Window
{
    public FaultTypesWindow()
    {
        InitializeComponent();
        DataContext = new FaultTypeViewModel(this);
    }


    private void DataGridDoubleTappedHandler(object? sender, TappedEventArgs e)
    {
        if (DataContext is FaultTypeViewModel vm)
        {
            vm.EditSelectedFaultType();
        }
    }
}