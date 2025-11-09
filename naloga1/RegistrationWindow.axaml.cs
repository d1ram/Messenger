using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.TextFormatting.Unicode;
using naloga1.ViewModels;

namespace naloga1;

public partial class RegistrationWindow : Window
{
    private RegistrationViewModel _viewModel;
    public RegistrationWindow(RegistrationViewModel registrationViewModel)
    {
        _viewModel = registrationViewModel;
        InitializeComponent();
        DataContext = _viewModel;
        _viewModel.CloseAction = Close;
    }
    private void Close(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
