using System;
using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels.FaultTypeViewModels;

public partial class FaultTypeEditViewModel: ViewModelBase
{
    private readonly FaultType _faultType;
    
    [ObservableProperty] private string _id;
    [ObservableProperty] private string _modelId;
    [ObservableProperty] private string _description;
    [ObservableProperty] private string _symptoms;
    [ObservableProperty] private string _repairMethods;
    
    public FaultTypeEditViewModel(FaultType faultType, Window window) : base(window)
    {
        _faultType = faultType;
        _modelId = faultType.ModelId;
        _id = faultType.Id;
        _description = faultType.Description;
        _symptoms = faultType.Symptoms;
        _repairMethods = faultType.RepairMethods;
    }
        
    [RelayCommand]
    private void Save()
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
            context.Remove(_faultType);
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