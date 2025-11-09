using System;

namespace naloga1.ViewModels;

public class MessageViewModel
{
    public string Text { get; }
    public string SenderName { get; }
    public DateTime Time { get; }
    public string MessageType { get; } // "Text", "Code"
    public string Language { get; } // для code messages
}

public class ChatViewModel  
{
    public int ChatId { get; }
    public string CompanionName { get; }
    public string LastMessage { get; }
    public string AvatarUrl { get; }
}