using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaDataBaseFirstComputerSystem.Models;
using Avalonia.Controls;
using System;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public partial class SparePartEditViewModel : ViewModelBase
{
    private readonly Window _window;
    private readonly SparePart _sparePart;

    [ObservableProperty] private string _id;
    [ObservableProperty] private string _name;
    [ObservableProperty] private string _price;
    [ObservableProperty] private string _functions;

    public SparePartEditViewModel(SparePart sparePart, Window window) 
        : base(window)
    {
        _window = window;
        _sparePart = sparePart;
        _id = sparePart.Id;
        _name = sparePart.Name;
        _price = sparePart.Price.ToString();
        _functions = sparePart.Functions;
    }

    [RelayCommand]
    private void Save()
    {
        using var context = new ComputerServiceContext();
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
            context.SpareParts.Remove(_sparePart);
            context.SpareParts.Add(newSparePart);
            context.SaveChanges();
            Cancel();
        } catch (Exception ex)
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