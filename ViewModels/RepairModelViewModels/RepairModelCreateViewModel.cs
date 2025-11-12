using System;
using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels.RepairModelViewModels;

public partial class RepairModelCreateViewModel: ViewModelBase
{
    
    [ObservableProperty] private string _id = string.Empty;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _type = string.Empty;
    [ObservableProperty] private string _producer = string.Empty;
    [ObservableProperty] private string _properties = string.Empty;
    [ObservableProperty] private string _features = string.Empty;
    [ObservableProperty] private DateTimeOffset _doDate = DateTimeOffset.Now;

    public RepairModelCreateViewModel(Window window) : base(window)
    {
        
    }
    
    [RelayCommand]
    private void Create()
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