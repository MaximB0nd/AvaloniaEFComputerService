using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaDataBaseFirstComputerSystem.ViewModels;

namespace AvaloniaDataBaseFirstComputerSystem.Views;

public partial class MessageBox : Window
{
    public MessageBox(string message)
    {
        
        InitializeComponent();
        DataContext = new MessageBoxViewModel(message, this);
    }
}