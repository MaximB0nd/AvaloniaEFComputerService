using System;
using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels.FaultTypeViewModels;

public partial class FaultTypeCreateViewModel: ViewModelBase
{
    [ObservableProperty] private string _id = string.Empty;
    [ObservableProperty] private string _modelId = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private string _symptoms = string.Empty;
    [ObservableProperty] private string _repairMethods = string.Empty;
    
    public FaultTypeCreateViewModel(Window window) : base(window)
    {
        
    }
    
    [RelayCommand]
    private void Create()
    {
        using var context = new ComputerServiceContext();
        if (
            string.IsNullOrWhiteSpace(Id) ||
            string.IsNullOrWhiteSpace(ModelId) || 
            string.IsNullOrWhiteSpace(Description) ||
            string.IsNullOrWhiteSpace(Symptoms) || 
            string.IsNullOrWhiteSpace(RepairMethods)
        )
        {
            ShowMessageBox("Fill out all the fields.");
            return;
            
        }

        var newFaultType = new FaultType
        {
            Id = Id,
            ModelId = ModelId, 
            Description = Description, 
            Symptoms = Symptoms, 
            RepairMethods = RepairMethods
        };
        try
        {
            context.FaultTypes.Add(newFaultType);
            context.SaveChanges();
            Cancel();
        }
        catch (Exception ex)
        {
            ShowMessageBox(ex.Message);
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        _window.Close();
    }

}