using System;

namespace naloga1
{
    public interface IMessage
    {
        public IUser Sender { get; }
        public DateTime Time { get; }
        public int ID { get; }
        public string Text { get; }
    }

    public class TextMessage : IMessage
    {
        public int ID { get; private set; }
        public IUser Sender { get; private set; }
        public DateTime Time { get; private set; }
        public string Text { get; set; }

        public TextMessage(IUser sender, string text, int id, DateTime time)
        {
            // interface fields
            ID = id;
            Sender = sender;
            Time = time;
            // own fields
            Text = text;
        }

        public override string ToString()
        {
            return $"{ID}, {Sender.ToString()}, {Time.ToString()}\n{Text}";
        }
    }

    public class CodeMessage : IMessage
    {
        public int ID { get; private set; }
        public IUser Sender { get; private set; }
        public DateTime Time { get; private set; }
        public string Text { get; private set; }
        public string Language { get; set; }

        public CodeMessage(IUser sender, string text, int id, string language, DateTime time)
        {
            ID = id;
            Sender = sender;
            Time = time;
            // own fields
            Text = text;
            Language = language;
        }
        
        public override string ToString()
        {
            return $"{ID}, {Sender.ToString()}, {Time.ToString()}\n{Language}, {Text}";
        }
    }
}