using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.ViewModels.FaultTypeViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views.FaultType;

public partial class FaultTypeCreateWindow : Window
{
    public FaultTypeCreateWindow()
    {
        InitializeComponent();
        DataContext = new FaultTypeCreateViewModel(this);
    }
}