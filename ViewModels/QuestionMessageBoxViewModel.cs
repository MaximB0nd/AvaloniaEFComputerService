using Avalonia.Controls;
using AvaloniaDataBaseFirstComputerSystem.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaDataBaseFirstComputerSystem.ViewModels;

public partial class QuestionMessageBoxViewModel: ObservableObject
{
    private readonly Window _window;
    
    [ObservableProperty] private string _message;

    public QuestionMessageBoxViewModel(string message, Complition complition, QuestionMessageBox owner)
    {
        _onResultSet = complition;
        _window = owner;
        _message = message;
    }
    
    [RelayCommand]
    public void Approve()
    {
        Close(true);
    }

    [RelayCommand]
    public void Cancel()
    {
        Close(false);
    }
    
    public delegate void Complition(bool result);
    private readonly Complition _onResultSet;
    
    public void Close(bool result)
    {
        _onResultSet(result);
        _window.Close();
    }
    
}