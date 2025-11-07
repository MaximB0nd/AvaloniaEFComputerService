using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public partial class MessageBoxViewModel: ViewModelBase
{
    private readonly Window _window;
    
    [ObservableProperty] private string _message;

    public MessageBoxViewModel(string message, Window owner) : base(owner)
    {
        _window = owner;
        _message = message;
    }

    [RelayCommand]
    public void Okey()
    {
        _window.Close();
    }
}