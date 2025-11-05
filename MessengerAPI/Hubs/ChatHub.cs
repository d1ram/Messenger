using MessengerAPI.Dto;
using Microsoft.AspNetCore.SignalR;
using MessengerAPI.Models;
using MessengerAPI.Services;

namespace MessengerAPI.Hubs
{
    public class ChatHub : Hub
    {
        private readonly MessageService _messageService;
        private readonly UserService _userService;
        private readonly ChatService _chatService;
        
        public ChatHub(MessageService messageService, UserService userService, ChatService chatService)
        {
            _messageService = messageService;
            _userService = userService;
            _chatService = chatService;
        }
        
        public async Task SendTextMessage(int senderId, int chatId, string text)
        {
            // создаём сообщение в БД
            var sender = _userService.GetUserById(senderId);
            var chat = _chatService.GetChat(chatId);
            var message = _messageService.SendTextMessage(sender, chat, text);
            
            var response = new MessageResponseDto
            {
                Id = message.Id,
                ChatId = message.ChatId,
                UserId = message.UserId,
                Text = message.Text,
                SentAt = message.SentAt
            };

            // пушим сообщение всем пользователям чата
            var chatUsers = message.Chat.Users;
            foreach (var user in chatUsers)
            {
                if (user.Id == senderId) continue;

                await Clients.User(user.Id.ToString()).SendAsync("ReceiveMessage", response);
            }
        }
        public async Task SendCodeMessage(int senderId, int chatId, string code, string language)
        {
            var sender = _userService.GetUserById(senderId);
            var chat = _chatService.GetChat(chatId);
            var message = _messageService.SendCodeMessage(sender, chat, code, language);
            var response = new MessageResponseDto
            {
                Id = message.Id,
                ChatId = message.ChatId,
                UserId = message.UserId,
                Code = message.Code,
                Language = message.Language,
                SentAt = message.SentAt
            };
            
            // пушим сообщение всем пользователям чата
            var chatUsers = message.Chat.Users;
            foreach (var user in chatUsers)
            {
                if (user.Id == senderId) continue;

                await Clients.User(user.Id.ToString()).SendAsync("ReceiveMessage", response);
            }
        }
        public async Task NotifyChatDeleted(int chatId, List<int> userIds)
        {
            foreach (var userId in userIds)
            {
                await Clients.User(userId.ToString()).SendAsync("ChatDeleted", chatId);
            }
        }
        public async Task NotifyChatCreated(int chatId, List<int> userIds)
        {
            foreach (var uid in userIds)
            {
                await Clients.User(uid.ToString()).SendAsync("ChatCreated", chatId);
            }
        }
    }
}