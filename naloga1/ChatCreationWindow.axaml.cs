using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Linq;
using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;
using naloga1.ViewModels;

namespace naloga1;

public partial class ChatCreationWindow : Window
{
    private ChatCreationViewModel _chatCreationViewModel;
    public ChatCreationWindow(ChatCreationViewModel chatCreationViewModel)
    {
        _chatCreationViewModel = chatCreationViewModel;
        InitializeComponent();
    }
    public void CloseWindow(object? sender, RoutedEventArgs e){
    
        Close();
    }
    public void CreateChat(object? sender, RoutedEventArgs e)
    {
        if (UserNickName.Text != null)
        {
            if (_chatCreationViewModel.CreateChat(UserNickName.Text))
            {
                Close();
            }
        }
    }
}