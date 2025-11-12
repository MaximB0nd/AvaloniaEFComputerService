using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.ViewModels.FaultTypeViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views.FaultType;

public partial class FaultTypeEditWindow : Window
{
    public FaultTypeEditWindow(Models.FaultType faultType)
    {
        InitializeComponent();
        DataContext = new FaultTypeEditViewModel(faultType, this);
    }
}