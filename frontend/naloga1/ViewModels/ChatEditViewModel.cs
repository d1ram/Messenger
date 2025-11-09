using System;
using System.ComponentModel;
using System.Windows.Input;

namespace naloga1.ViewModels;

public class ChatEditViewModel
{
    private IChatService _chatService;
    private int _chatId;
    public ICommand EditChatCommand { get; }
    public Action? CloseAction { get; set; }

    public ChatEditViewModel(IChatService chatService, int chatId)
    {
        _chatService = chatService;
        _chatId = chatId;
        EditChatCommand = new RelayCommand(EditChat);
    }

    private void EditChat()
    {
        _chatService.EditChat(_chatId);
    }
}