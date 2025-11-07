using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AvaloniaDataBaseFirstComputerSystem.Models;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Views;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public partial class SparePartsViewModel : ObservableObject
{
    private readonly ComputerServiceContext _context;
    private readonly Window _window;

    [ObservableProperty] private ObservableCollection<SparePart> _spareParts = new();
    [ObservableProperty] private SparePart? _selectedSparePart;

    public SparePartsViewModel(Window window)
    {
        _context = ComputerServiceContext.Shared;
        _window = window;
        LoadSpareParts();
    }

    private void LoadSpareParts()
    {
        SpareParts.Clear();
        var parts = _context.SpareParts.ToList();
        foreach (var part in parts)
        {
            SpareParts.Add(part);
        }
    }

    [RelayCommand]
    private void CreateNewSparePart()
    {
        var createWindow = new SparePartCreateWindow();
        createWindow.Closed += (s, e) => LoadSpareParts();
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
        /*
        if (SelectedSparePart == null) return;

        var dialog = new MessageBox.Avalonia.MessageBoxManager(
            "Подтверждение удаления",
            $"Вы уверены, что хотите удалить запчасть '{SelectedSparePart.Name}'?",
            MessageBox.Avalonia.Enums.ButtonEnum.YesNo,
            MessageBox.Avalonia.Enums.Icon.Warning);

        var result = await dialog.Show();
        
        if (result == MessageBox.Avalonia.Enums.ButtonResult.Yes)
        {
            _context.SpareParts.Remove(SelectedSparePart);
            _context.SaveChanges();
            LoadSpareParts();
        }
        */
    }
}