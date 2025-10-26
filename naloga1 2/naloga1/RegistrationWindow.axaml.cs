using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using naloga1.ViewModels;

namespace naloga1;

public partial class RegistrationWindow : Window
{
    private RegistrationViewModel _registrationViewModel;
    public RegistrationWindow(RegistrationViewModel registrationViewModel)
    {
        _registrationViewModel = registrationViewModel;
        InitializeComponent();
    }
    private void Close(object? sender, RoutedEventArgs e)
    {
        Close();
    }
    private void RegisterUser(object? sender, RoutedEventArgs e)
    {
        if (UserNameTextBox.Text != null && UserAvatarURLTextBox.Text != null)
        {
            ChangeStatusText("Processing...");
            if (_registrationViewModel.RegisterUser(UserNameTextBox.Text, UserAvatarURLTextBox.Text))
            {
                ChangeStatusText("Register completed!");
                StatusTextBlock.Foreground = new SolidColorBrush(Colors.ForestGreen);
                Close();
            }
            else
            {
                ChangeStatusText("Error! Could not register user! (Name already taken!)");
                StatusTextBlock.Foreground = new SolidColorBrush(Colors.Brown);
            }
        }
        else
        {
            ChangeStatusText("Name or Avatar URL is empty!");
            StatusTextBlock.Foreground = new SolidColorBrush(Colors.Brown);
        }
    }

    private void ChangeStatusText(string statusString)
    {
        StatusTextBlock.Text = statusString;
    }

    private void LoginUser(object? sender, RoutedEventArgs e)
    {
        if (UserNameTextBox.Text != null)
        {
            ChangeStatusText("Processing...");
            if (_registrationViewModel.Login(UserNameTextBox.Text))
            {
                ChangeStatusText("Login completed!");
                StatusTextBlock.Foreground = new SolidColorBrush(Colors.ForestGreen);
                Close();
            }
            else
            {
                ChangeStatusText("Error! Could not login user! (No account with that name!)");
                StatusTextBlock.Foreground = new SolidColorBrush(Colors.Brown);
            }
        }
        else
        {
            ChangeStatusText("Name field is empty!");
            StatusTextBlock.Foreground = new SolidColorBrush(Colors.Brown);
        }
    }
}
