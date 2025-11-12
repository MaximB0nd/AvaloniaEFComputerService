using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.Models;
using AvaloniaDataBaseFirstComputerSystem.ViewModels.RepairModelViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views.RepairModel;

public partial class RepairModelEditWindow : Window
{
    public RepairModelEditWindow(Models.RepairModel repairModel)
    {
        InitializeComponent();
        DataContext = new RepairModelEditViewModel(repairModel, this);
    }
}