using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Views;
using AvaloniaDataBaseFirstComputerSystem.Views.FaultType;
using AvaloniaDataBaseFirstComputerSystem.Views.RepairModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel(Window window) : base(window)
    {
        _window = window;
    }
    
    [RelayCommand]
    private void OnSelectedFaultTypesPage()
    {
        var faultTypeWindow = new FaultTypesWindow();
        faultTypeWindow.Show();
    }
    
    [RelayCommand]
    private void OnSelectedRepairModelsPage()
    {
        var repairModelWindow = new RepairModelWindow();
        repairModelWindow.Show();
    }
    
    [RelayCommand]
    private void OnSelectedSparePartsPage()
    {
        var sparePartsWindow = new SparePartsWindow();
        sparePartsWindow.Show();
    }
}