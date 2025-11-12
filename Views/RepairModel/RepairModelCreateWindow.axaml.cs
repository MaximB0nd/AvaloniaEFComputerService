using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.ViewModels.RepairModelViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views.RepairModel;

public partial class RepairModelCreateWindow : Window
{
    public RepairModelCreateWindow()
    {
        InitializeComponent();
        DataContext = new RepairModelCreateViewModel(this);
    }
}