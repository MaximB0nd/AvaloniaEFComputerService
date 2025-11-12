using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Models;
using AvaloniaDataBaseFirstComputerSystem.Views;
using AvaloniaDataBaseFirstComputerSystem.Views.FaultType;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels.FaultTypeViewModels;

public partial class FaultTypeViewModel: ViewModelBase
{
    
    [ObservableProperty] private ObservableCollection<FaultType> _faultTypes = new();
    [ObservableProperty] private FaultType? _selectedFaultType;
    
    public FaultTypeViewModel(Window window) : base(window)
    {
        LoadFaultTypes();
    }
    
    private void LoadFaultTypes()
    {
        using var context = new ComputerServiceContext();
        FaultTypes.Clear();
        var parts = context.FaultTypes.ToList();
        foreach (var part in parts)
        {
            FaultTypes.Add(part);
        }
    }

    [RelayCommand]
    private void CreateNewFaultType()
    {
        
        var createWindow = new FaultTypeCreateWindow();
        createWindow.Closed += (sender, args) => LoadFaultTypes();
        createWindow.ShowDialog(_window);
        
    }

    [RelayCommand]
    private void EditFaultType()
    {
        if (SelectedFaultType == null) return;

        LoadFaultTypes();
    }

    [RelayCommand]
    private void DeleteFaultType()
    {
        if (SelectedFaultType == null) return;

        ShowQuestionMessageBox("Do you want to delete selected FaultType?", OnChoseGot);
    }
    
    public void EditSelectedFaultType()
    {
        if (SelectedFaultType == null) return;
        
        var createWindow = new FaultTypeEditWindow(SelectedFaultType);
        createWindow.Closed += (sender, args) => LoadFaultTypes();
        createWindow.ShowDialog(_window);
        
    }

    private void OnChoseGot(bool result)
    {
        using var context = new ComputerServiceContext();
        if (result)
        {
            if (SelectedFaultType == null) return;
            context.FaultTypes.Remove(SelectedFaultType);
            context.SaveChanges();
            LoadFaultTypes();
        }
    }
}