using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public class ViewModelBase : ObservableObject
{
    private Window _window;

    public ViewModelBase (Window window)
    {
        _window = window;
    }

    public void ShowMessageBox(string message)
    {
        var window = new MessageBox(message);
        window.ShowDialog(_window);
    }
}