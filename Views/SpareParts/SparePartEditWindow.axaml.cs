using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.Models;
using AvaloniaDataBaseFirstComputerSystem.ViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views;

public partial class SparePartEditWindow : Window
{
    public SparePartEditWindow(SparePart sparePart)
    {
        InitializeComponent();
        DataContext = new SparePartEditViewModel(sparePart, this);
    }
}