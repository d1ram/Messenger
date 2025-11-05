using MessengerAPI.Data;
using MessengerAPI.Factories;
using MessengerAPI.Hubs;
using MessengerAPI.Models;
using MessengerAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=/Users/ivanpochinok/2 letnik/1 semestr/UPORABNIŠKI VMESNIKI/MessengerAPI/MessengerAPI/MessengerAPI/app.db"));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = false
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // для SignalR передача токена через query string
                var accessToken = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddSignalR();

builder.Services.AddScoped<IUserFactory, UserFactory>();
builder.Services.AddScoped<IUsersFactory, UsersFactory>();
builder.Services.AddScoped<IChatsFactory, ChatsFactory>();
builder.Services.AddScoped<PrivateChatFactory>(); // пример, если используется
builder.Services.AddScoped<IMessagesFactory, MessagesFactory>();
builder.Services.AddScoped<TextMessageFactory>();
builder.Services.AddScoped<CodeMessageFactory>();

// Сервисы
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<MessageService>();
builder.Services.AddScoped<AuthService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.MapHub<ChatHub>("/chatHub");

app.Run();
