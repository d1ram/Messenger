using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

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
    private void RegisterUser(object? sender, RoutedEventArgs e)
    {
        // App.UserService.CreateUser(UserNameTextBox.Text, SolidColorBrush.Parse(UserColorTextBox.Text), UserAvatarURLTextBox.Text);
        // App.UserService.RegisterUser(App.UserService.GetUser(UserNameTextBox.Text)); 
        Close();
    }

    // private void Login(object? sender, RoutedEventArgs e)
    // {
    //     if (App.UserService.Login(UserNameTextBox.Text))
    //     {
    //         Close();
    //     }
    //     else
    //     {
    //         StatusTextBlock.Text = "Incorect Data";
    //         StatusTextBlock.Foreground = new SolidColorBrush(Colors.Firebrick);
    //     }
    // }
}
