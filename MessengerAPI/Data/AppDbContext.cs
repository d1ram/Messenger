using Microsoft.EntityFrameworkCore;
using MessengerAPI.Models;

namespace MessengerAPI.Data;
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Chat> Chats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Message>()
                .HasDiscriminator<string>("MessageType")
                .HasValue<TextMessage>("Text")
                .HasValue<CodeMessage>("Code");
            
            modelBuilder.Entity<Chat>()
                .HasMany(c => c.Users)
                .WithMany(u => u.Chats)
                .UsingEntity(j => j.ToTable("UserChats"));
            
            modelBuilder.Entity<Chat>()
                .HasMany(c => c.Messages)
                .WithOne(m => m.Chat)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<Chat>()
                .HasDiscriminator<string>("ChatType")
                .HasValue<PrivateChat>("Private");
            
            modelBuilder.Entity<User>()
                .HasDiscriminator<string>("UserType")
                .HasValue<StandartUser>("Standard");
        }
    }