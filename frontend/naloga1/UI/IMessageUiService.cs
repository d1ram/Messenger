using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace naloga1.UI;

public interface IMessageUiService
{
    public Border CreateTextMessageContent(TextMessage message);
    public Border CreateCodeMessageContent(CodeMessage message);
    public void SetCurrentUser(IUser user);
}

public class MessageUiService : IMessageUiService
{
    private IUser _currentUser { get; set; }

    public MessageUiService(IUser currentUser)
    {
        _currentUser = currentUser;
    }
    public MessageUiService() { }

    public void SetCurrentUser(IUser user)
    {
        _currentUser = user;
    }

    private bool IsCurrentUser(IUser user) => _currentUser.ID == user.ID;
    
    public Border CreateTextMessageContent(TextMessage message)
    {
        return new Border
        {
            HorizontalAlignment = (IsCurrentUser(message.Sender) ? HorizontalAlignment.Right : HorizontalAlignment.Left) ,
            Opacity = 0.8,
            BorderThickness = new Thickness(2),
            CornerRadius = new CornerRadius(20),
            Padding = new Thickness(5),
            Margin = new Thickness(0,5,0,0),
            MinWidth = 75,
            MaxWidth = 400,

            Child = new StackPanel
            {
                Children =
                {
                    new TextBlock
                    {
                        Text = message.Text,
                        Foreground = new SolidColorBrush(Colors.White),
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(5, 2, 5, 0),
                        HorizontalAlignment = (IsCurrentUser(message.Sender) ? HorizontalAlignment.Right : HorizontalAlignment.Left)
                    },
                    new TextBlock
                    {
                        Text = message.Time.ToString("HH:mm"),
                        FontSize = 10,
                        Foreground = SolidColorBrush.Parse("#9CA3AF"),
                        HorizontalAlignment = (IsCurrentUser(message.Sender) ? HorizontalAlignment.Left : HorizontalAlignment.Right),
                        Margin = new Thickness(5, 5, 5, 0)
                    }
                }
            }
        };
    }
    public Border CreateCodeMessageContent(CodeMessage message)
    {
        return new Border
        {
            HorizontalAlignment = (IsCurrentUser(message.Sender) ? HorizontalAlignment.Right : HorizontalAlignment.Left) ,
            Background = new SolidColorBrush(Colors.LightGray),
            BorderBrush = SolidColorBrush.Parse("#252422"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(5),
            Padding = new Thickness(5),
            Margin = new Thickness(0,5,0,0),
            MaxWidth = 400,

            Child = new StackPanel
            {
                Children =
                {
                    new TextBlock 
                    { 
                        Text = $"📝 {message.Language.ToUpper()} • {message.Sender.Nickname}",
                        FontWeight = FontWeight.Bold,
                        FontSize = 12,
                        Foreground = new SolidColorBrush(Colors.Black)
                    },
                    new Border
                    {
                        Background = new SolidColorBrush(Colors.White),
                        BorderThickness = new Thickness(1),
                        BorderBrush = new SolidColorBrush(Colors.LightGray),
                        Padding = new Thickness(8),
                        Margin = new Thickness(0, 5, 0, 0),
                        Child = new TextBlock
                        {
                            Text = message.Text,
                            FontFamily = new FontFamily("Consolas"),
                            FontSize = 12,
                            TextWrapping = TextWrapping.Wrap
                        }
                    },
                    new TextBlock
                    {
                        Text = message.Time.ToString("HH:mm"),
                        FontSize = 10,
                        Foreground = new SolidColorBrush(Colors.Gray),
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Margin = new Thickness(0, 5, 0, 0)
                    }
                }
            }
        };
    }
}