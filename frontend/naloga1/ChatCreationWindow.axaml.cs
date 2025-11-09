using Avalonia.Controls;
using Avalonia.Interactivity;
using naloga1.ViewModels;

namespace naloga1;

public partial class ChatCreationWindow : Window
{
    private ChatCreationViewModel _viewModel;
    public ChatCreationWindow(ChatCreationViewModel chatCreationViewModel)
    {
        InitializeComponent();
        _viewModel = chatCreationViewModel;
        DataContext = _viewModel;
        _viewModel.CloseAction = Close;
    }
    public void CloseWindow(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}