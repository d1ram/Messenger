using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using static naloga1.User;
using static naloga1.Message;

namespace naloga1;

public partial class SettingsWindow : Window
{
    private User _selectedUser;
    public SettingsWindow()
    {
        InitializeComponent();
        LoadUsersToTreeView();
    }
    
    private void LoadUsersToTreeView()
    {
        TreeView.Items.Clear();
        
        foreach (var user in App.UserDataBase.Users)
        {
            if (user.Value.ID != App.UserService.CurrentUser.ID)
            {
                var treeViewItem = new TreeViewItem
                {
                    Header = CreateUserHeader(user.Value),
                    Tag = user.Value // saving tag to user
                };
                
                treeViewItem.PointerPressed += (s, e) => 
                {
                    _selectedUser = user.Value;
                    MarkAsSelected(treeViewItem);
                };
            
                TreeView.Items.Add(treeViewItem);
            }
        }
    }
    
    private void MarkAsSelected(TreeViewItem selectedItem)
    {
        // Сбрасываем выделение у всех
        foreach (var item in TreeView.Items.OfType<TreeViewItem>())
        {
            item.Background = Brushes.Transparent;
        }
        
        // Выделяем выбранный
        selectedItem.Background = new SolidColorBrush(Colors.LightBlue);
    }
    private StackPanel CreateUserHeader(User user)
    {
        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Children =
            {
                new Border
                {
                    Width = 20,
                    Height = 20,
                    CornerRadius = new CornerRadius(10),
                    Background = user.BorderColor,
                    Margin = new Thickness(0, 0, 5, 0)
                },
                new TextBlock 
                { 
                    Text = user.Nickname,
                    VerticalAlignment = VerticalAlignment.Center
                }
            }
        };
    }

    public void CloseWindow(object? sender, RoutedEventArgs e)
    {
        Close();
    }
    public void CreateChat(object? sender, RoutedEventArgs e)
    {
        if (_selectedUser != null)
        {
            App.ChatService.CreatePrivateChat(_selectedUser);
            Close();
        }
        else
        {
            // Покажи сообщение об ошибке
            var dialog = new Window { Title = "Error", Content = "Please select a user first!", Width = 200, Height = 50, Foreground = new SolidColorBrush(Colors.Red)};
            dialog.ShowDialog(this);
        }
    }
}