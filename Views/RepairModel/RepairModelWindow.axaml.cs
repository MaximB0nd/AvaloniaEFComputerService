using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.ViewModels.RepairModelViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views.RepairModel;

public partial class RepairModelWindow : Window
{
    public RepairModelWindow()
    {
        InitializeComponent();
        DataContext = new RepairModelViewModel(this);
    }

    private void DataGridDoubleTappedHandler(object? sender, TappedEventArgs e)
    {
        if (DataContext is RepairModelViewModel vm)
        {
            vm.EditSelectedRepairModel();
        }
    }
}