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
    public SettingsWindow()
    {
        InitializeComponent();
    }
    
    private void CloseWindow(object? sender, RoutedEventArgs e)
    {
        Close();
    }
    private void CreateUser(object? sender, RoutedEventArgs e)
    {
        var newUser = new User(UserNameTextBox.Text, SolidColorBrush.Parse(UserColorTextBox.Text), UserAvatarURLTextBox.Text);
        MainWindow.listOfChats.Add(MainWindow.ChatID, new PrivateChat(newUser, MainWindow.ChatID));
        MainWindow.ChatID++;
        Close();
    }
}