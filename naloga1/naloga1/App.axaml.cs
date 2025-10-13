using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace naloga1;

public partial class App : Application
{
    public static UserService UserService { get; private set; } = new UserService();
    public static ChatService ChatService { get; private set; }
    public static ChatContainer ChatContainer { get; private set; }
    public static UserDataBase UserDataBase { get; private set; }

    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        UserService = new UserService();
        ChatService = new ChatService(UserService);
        ChatContainer = new ChatContainer();
        UserDataBase = new UserDataBase();
        
        UserService.CreateTestUsers();
    }
    

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}