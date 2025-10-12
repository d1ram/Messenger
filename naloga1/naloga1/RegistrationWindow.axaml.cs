using Avalonia.Controls;
using Avalonia.Interactivity;

namespace naloga1;

public partial class RegistrationWindow : Window
{
    public RegistrationWindow()
    {
        InitializeComponent();
    }
    private void Close(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void CreateUser(object? sender, RoutedEventArgs e)
    {
        var newUser = MainWindow.CreateUser(UserNameTextBox.Text, UserColorTextBox.Text, UserAvatarURLTextBox.Text, true);
        App.UserService.RegisterUser(newUser);
        Close();
    }
}
