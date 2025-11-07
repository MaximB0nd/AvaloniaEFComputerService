using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Views;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private Window _window;
    private SparePartsWindow? _sparePartsWindow = null;
    public MainWindowViewModel(Window window) : base(window)
    {
        this._window = window;
    }
    
    [RelayCommand]
    private void OnSelectedFaultTypesPage() {
        
    }
    
    [RelayCommand]
    private void OnSelectedRepairModelsPage()
    {
        
    }
    
    [RelayCommand]
    private void OnSelectedSparePartsPage()
    {
        _sparePartsWindow = new SparePartsWindow();
        _sparePartsWindow.ShowDialog(_window);
    }
}