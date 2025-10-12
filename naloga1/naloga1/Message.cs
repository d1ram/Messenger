using System;
using System.Collections.ObjectModel;
using Avalonia.Input;
using Avalonia.Media;

namespace naloga1
{
    public class User
    {
        public string Nickname { get; set; } = string.Empty;
        public SolidColorBrush BorderColor { get; set; } = new SolidColorBrush(Colors.Gray);
        public string AvatarUrl { get; set; }
        public bool IsMe { get; set; }
        public ObservableCollection<int> ChatIDs { get; set; }
        public event Action UserCreated;
        public event Action<int> ChatAdded;

        public User(string nickname, SolidColorBrush borderColor, string avatarUrl, bool isMe = false)
        {
            Nickname = nickname;
            BorderColor = borderColor;
            AvatarUrl = avatarUrl;
            IsMe = isMe;
            ChatIDs = new ObservableCollection<int>();
            UserCreated?.Invoke();
        }

        public User()
        {
            IsMe = false;
            AvatarUrl = string.Empty;
            ChatIDs = new ObservableCollection<int>();
            UserCreated?.Invoke();
        }

        public void AddChatToUser(int ChatID)
        {
            ChatIDs.Add(ChatID);
            ChatAdded.Invoke(ChatID);
        }
    }

    public abstract class Message
    {
        public User Sender { get; set; }
        public DateTime Time { get; set; }
        public int ID { get; set; }

        protected Message(User sender, int id)
        {
            Sender = sender;
            Time = DateTime.Now;
            ID = id;
        }
        public Message(){}
        
        public override string ToString()
        {
            return $"{ID}, {Sender.Nickname}, {Time}";
        }
    }

    public class TextMessage : Message
    {
        public string Text { get; set; }

        public TextMessage(User sender, string text, int id) : base(sender, id)
        {
            Text = text;
        }

        public override string ToString()
        {
            return base.ToString() + $"\n{Text}";
        }
    }

    public class CodeMessage : Message
    {
        public string CodeText { get; set; }
        public string Language { get; set; }

        public CodeMessage(User sender, string codeText, string language, int id) : base(sender, id)
        {
            CodeText = codeText;
            Language = language;
        }
        
        public override string ToString()
        {
            return base.ToString() + $"\n{Language}, {CodeText}";
        }
    }
}