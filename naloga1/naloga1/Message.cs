using System;
using System.Collections.ObjectModel;
using Avalonia.Input;
using Avalonia.Media;

namespace naloga1
{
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