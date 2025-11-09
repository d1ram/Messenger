using Avalonia.Controls;
using Avalonia.Interactivity;
using naloga1.ViewModels;

namespace naloga1;

public partial class ChatEditWindow : Window
{
    private ChatEditViewModel _viewModel;
    public ChatEditWindow(ChatEditViewModel chatEditViewModel)
    {
        InitializeComponent();
        _viewModel = chatEditViewModel;
        DataContext = _viewModel;
        _viewModel.CloseAction = Close;
    }
    public void CloseWindow(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}