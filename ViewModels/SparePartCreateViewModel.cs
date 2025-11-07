using System;
using AvaloniaDataBaseFirstComputerSystem.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Controls;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public partial class SparePartCreateViewModel : ViewModelBase
{
    private readonly ComputerServiceContext _context;
    private readonly Window _window;

    [ObservableProperty] private string _id = string.Empty;
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string _price = string.Empty;
    [ObservableProperty] private string _functions = string.Empty;
    public SparePartCreateViewModel(Window window) : base(window)
    {
        _window = window;
        _context = ComputerServiceContext.Shared;
    }

    [RelayCommand]
    private void Create()
    {
        if (string.IsNullOrWhiteSpace(Id) ||
            string.IsNullOrWhiteSpace(Name) || 
            string.IsNullOrWhiteSpace(Price) || 
            string.IsNullOrWhiteSpace(Functions))
        {
            ShowMessageBox("Fill out all the fields.");
            return;
            
        }

        if (!double.TryParse(Price, out double priceValue))
        {
            ShowMessageBox("Price is not a number");
            return;
        }

        var newSparePart = new SparePart
        {
            Id = Id,
            Name = Name,
            Price = priceValue,
            Functions = Functions
        };
        try
        {
            _context.SpareParts.Add(newSparePart);
            _context.SaveChanges();
            Cancel();
        }
        catch (Exception ex)
        {
            ShowMessageBox(ex.Message);
            _context.SpareParts.Remove(newSparePart);
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        _window.Close();
    }
}