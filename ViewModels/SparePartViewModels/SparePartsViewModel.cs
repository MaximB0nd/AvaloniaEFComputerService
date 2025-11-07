using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaDataBaseFirstComputerSystem.Models;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Views;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public partial class SparePartsViewModel : ViewModelBase
{
    private readonly Window _window;

    [ObservableProperty] private ObservableCollection<SparePart> _spareParts = new();
    [ObservableProperty] private SparePart? _selectedSparePart;

    public SparePartsViewModel(Window window) : base(window)
    {
        _window = window;
        LoadSpareParts();
    }

    private void LoadSpareParts()
    {
        using var context = new ComputerServiceContext();
        SpareParts.Clear();
        var parts = context.SpareParts.ToList();
        foreach (var part in parts)
        {
            SpareParts.Add(part);
        }
    }

    [RelayCommand]
    private void CreateNewSparePart()
    {
        var createWindow = new SparePartCreateWindow();
        createWindow.Closed += (sender, args) => LoadSpareParts();
        createWindow.ShowDialog(_window);
    }

    [RelayCommand]
    private void EditSparePart()
    {
        if (SelectedSparePart == null) return;

        LoadSpareParts();
    }

    [RelayCommand]
    private void DeleteSparePart()
    {
        if (SelectedSparePart == null) return;

        ShowQuestionMessageBox("Do you want to delete selected SparePart?", OnChoseGot);
    }
    
    public void EditSelectedSparePart()
    {
        if (SelectedSparePart == null) return;
        
        var createWindow = new SparePartEditWindow(SelectedSparePart);
        createWindow.Closed += (sender, args) => LoadSpareParts();
        createWindow.ShowDialog(_window);
    }

    private void OnChoseGot(bool result)
    {
        using var context = new ComputerServiceContext();
        if (result)
        {
            if (SelectedSparePart == null) return;
            context.SpareParts.Remove(SelectedSparePart);
            context.SaveChanges();
            LoadSpareParts();
        }
    }
}