using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.ViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views;

public partial class QuestionMessageBox : Window
{
    public bool Result;
    
    public QuestionMessageBox(string message, QuestionMessageBoxViewModel.Complition complition)
    {
        InitializeComponent();
        DataContext = new QuestionMessageBoxViewModel(message, complition, this);
    }
}