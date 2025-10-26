using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using naloga1.Factories;
using naloga1.UI;
using naloga1.ViewModels;

namespace naloga1;

public partial class App : Application
{
    private PrivateChatDataBase privateChatDataBase;
    private UserDataBase UserDataBase;
    private IUserService UserService;
    private IChatService PrivateChatService;
    private IMessageService messageService;
    private MainWindowViewModel mainWindowViewModel;
    private IChatsFactory chatsFactory;
    private IMessagesFactory messagesFactory;
    private IUsersFactory usersFactory;
    private IUserFactory userFactory;
    private IChatFactory chatFactory;
    private ITextMessageFactory textMessageFactory;
    private ICodeMessageFactory codeMessageFactory;

    private IAvatarService avatarService;
    private IChatUiService chatUiService;
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        privateChatDataBase = new PrivateChatDataBase();
        UserDataBase = new UserDataBase();
        
        userFactory = new UserFactory();
        chatFactory = new PrivateChatFactory();
        textMessageFactory = new TextMessageFactory();
        codeMessageFactory = new CodeMessageFactory();
        
        chatsFactory = new ChatsFactory(chatFactory);
        messagesFactory = new MessagesFactory(textMessageFactory, codeMessageFactory);
        usersFactory = new UsersFactory(userFactory);
        
        UserService = new UserService(UserDataBase, usersFactory);
        PrivateChatService = new PrivateChatService(UserService,privateChatDataBase,chatsFactory);
        messageService = new MessageService(PrivateChatService, messagesFactory);

        IAvatarService avatarService = new AvatarService(new SolidColorBrush(Colors.Blue).Color);
        IMessageUiService messageUiService = new MessageUiService();
        IChatUiService chatUiService = new ChatUiService(avatarService, messageUiService);
        
        mainWindowViewModel = new MainWindowViewModel(UserService, PrivateChatService, messageService, avatarService, chatUiService);
        // UserService.CreateTestUsers();
    }
    

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow(mainWindowViewModel);
        }

        base.OnFrameworkInitializationCompleted();
    }
}