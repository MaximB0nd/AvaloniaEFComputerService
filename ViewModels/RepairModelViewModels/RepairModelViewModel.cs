using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Models;
using AvaloniaDataBaseFirstComputerSystem.Views.RepairModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels.RepairModelViewModels;


public partial class RepairModelViewModel: ViewModelBase
{
    [ObservableProperty] private ObservableCollection<RepairModel> _repairModels = new();
    [ObservableProperty] private RepairModel? _selectedRepairModel;
    
    public RepairModelViewModel(Window window) : base(window)
    {
        LoadRepairModels();
    }
    
    private void LoadRepairModels()
    {
        using var context = new ComputerServiceContext();
        RepairModels.Clear();
        var parts = context.RepairModels.ToList();
        foreach (var part in parts)
        {
            RepairModels.Add(part);
        }
    }

    [RelayCommand]
    private void CreateNewRepairModel()
    {
        var createWindow = new RepairModelCreateWindow();
        createWindow.Closed += (_, _) => LoadRepairModels();
        createWindow.ShowDialog(_window);
    }

    [RelayCommand]
    private void EditRepairModel()
    {
        if (SelectedRepairModel == null) return;

        LoadRepairModels();
    }

    [RelayCommand]
    private void DeleteRepairModel()
    {
        if (SelectedRepairModel == null) return;

        ShowQuestionMessageBox("Do you want to delete selected RepairModel?", OnChoseGot);
    }
    
    public void EditSelectedRepairModel()
    {
        if (SelectedRepairModel == null) return;

        var createWindow = new RepairModelEditWindow(SelectedRepairModel);
        createWindow.Closed += (sender,args )=> LoadRepairModels();
        createWindow.ShowDialog(_window);
        
    }

    private void OnChoseGot(bool result)
    {
        using var context = new ComputerServiceContext();
        if (result)
        {
            if (SelectedRepairModel == null) return;
            context.RepairModels.Remove(SelectedRepairModel);
            context.SaveChanges();
            LoadRepairModels();
        }
    }
}