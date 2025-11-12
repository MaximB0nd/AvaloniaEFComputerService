using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public class ViewModelBase : ObservableObject
{
    internal Window _window;

    public ViewModelBase (Window window)
    {
        _window = window;
    }
    
    public void ShowMessageBox(string message)
    {
        var window = new MessageBox(message);
        window.ShowDialog(_window);
    }

    public void ShowQuestionMessageBox(string message, QuestionMessageBoxViewModel.Complition complition)
    {
        var window = new QuestionMessageBox(message, complition);
        window.ShowDialog(_window);
    }
}