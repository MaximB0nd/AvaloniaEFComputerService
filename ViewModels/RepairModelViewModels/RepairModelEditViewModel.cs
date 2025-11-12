using System;
using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels.RepairModelViewModels;

public partial class RepairModelEditViewModel: ViewModelBase
{
    private readonly RepairModel _repairModel;
    
    [ObservableProperty] private string _id;
    [ObservableProperty] private string _name;
    [ObservableProperty] private string _type;
    [ObservableProperty] private string _producer;
    [ObservableProperty] private string _properties;
    [ObservableProperty] private string _features;
    [ObservableProperty] private DateTimeOffset _doDate;
    
    public RepairModelEditViewModel(RepairModel repairModel, Window window) : base(window)
    {
        _repairModel = repairModel;
        _id =  repairModel.Id;
        _name = repairModel.Name;
        _type = repairModel.Type;
        _producer = repairModel.Producer;
        _properties = repairModel.Properties;
        _features = repairModel.Features;
        _doDate = repairModel.DoDate;
    }
    
    [RelayCommand]
    private void Save()
    {
        using var context = new ComputerServiceContext();
        if (
            string.IsNullOrWhiteSpace(Id) ||
            string.IsNullOrWhiteSpace(Name) || 
            string.IsNullOrWhiteSpace(Type) ||
            string.IsNullOrWhiteSpace(Producer) || 
            string.IsNullOrWhiteSpace(Properties) || 
            string.IsNullOrWhiteSpace(Features) 
        )
        {
            ShowMessageBox("Fill out all the fields.");
            return;
            
        }

        if (DoDate > DateTimeOffset.Now)
        {
            ShowMessageBox("Date can not be in the future");
            return;
        }

        var newRepairModel = new RepairModel
        {
            Id = Id,
            Name = Name,
            Type = Type, 
            Producer = Producer,
            Properties = Properties, 
            Features = Features,
            DoDate = DoDate.Date
        };
        try
        {
            context.RepairModels.Remove(_repairModel);
            context.RepairModels.Add(newRepairModel);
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