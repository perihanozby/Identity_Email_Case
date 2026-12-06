using Identity_Email_Case.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity_Email_Case.Context
{
    public class EmailContext:IdentityDbContext<AppUser>
    {
        public EmailContext(DbContextOptions<EmailContext> options) : base(options)
        {
        }
        public DbSet<Message> Messages { get; set; } 
        public DbSet<EmailVerificationCode> EmailVerificationCodes { get; set; } 
        public DbSet<MessageUserState> MessageUserStates { get; set; } 
        public DbSet<MessageCategory> MessageCategories { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //Message-Sender
            builder.Entity<Message>()
                .HasOne(x => x.Sender)
                .WithMany()
                .HasForeignKey(x => x.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            //Message-Receiver
            builder.Entity<Message>()
                .HasOne(x => x.Receiver)
                .WithMany()
                .HasForeignKey(x => x.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            //MessageUserState-Message
            builder.Entity<MessageUserState>()
                .HasOne(x => x.Message)
                .WithMany()
                .HasForeignKey(x => x.MessageId)
                .OnDelete(DeleteBehavior.Cascade);

            //MessageUserState-User
            builder.Entity<MessageUserState>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //Unique Index
            builder.Entity<MessageUserState>()
                .HasIndex(x => new { x.MessageId, x.UserId })
                .IsUnique();

            //MessageCategory-MessageUserState
            builder.Entity<MessageCategory>()
                .HasOne(x=>x.MessageUserState)
                .WithMany()
                .HasForeignKey(x => x.MessageUserStateId)
                .OnDelete(DeleteBehavior.Cascade);

            //MessageCategory-Category
            builder.Entity<MessageCategory>()
                .HasOne(x => x.Category)
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            //Unique Index
            builder.Entity<MessageCategory>()
                .HasIndex(x => new { x.MessageUserStateId, x.CategoryId })
                .IsUnique();

            //EmailVerificationCode-User
            builder.Entity<EmailVerificationCode>()
                .HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            //AppUSer Configuration
            builder.Entity<AppUser>()
                .Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();

            builder.Entity<AppUser>()
                .Property(x => x.Surname)
                .HasMaxLength(50)
                .IsRequired();

            builder.Entity<AppUser>()
                .Property(x => x.ImageUrl)
                .HasMaxLength(500);

            //Message Configuration
            builder.Entity<Message>()
                .Property(x => x.Subject)
                .HasMaxLength(200)
                .IsRequired();

            builder.Entity<Message>()
                .Property(x => x.Body)
                .IsRequired();

            // Category Configuration
            builder.Entity<Category>()
                .Property(x => x.CategoryName)
                .HasMaxLength(50)
                .IsRequired();

            builder.Entity<Category>()
                .Property(x => x.Color)
                .HasMaxLength(7)
                .IsRequired();

            builder.Entity<Category>()
                .HasIndex(x => x.CategoryName)
                .IsUnique();

            //EmailVerificationCode Configuration
            builder.Entity<EmailVerificationCode>()
                .Property(x => x.CodeHash)
                .HasMaxLength(64)
                .IsRequired();

            //Category Seed Data
            builder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Work", Color = "#182F8D" },
                new Category { CategoryId = 2, CategoryName = "Personal", Color = "#8EA0FD" },
                new Category { CategoryId = 3, CategoryName = "Important", Color = "#BA1A1A" },
                new Category { CategoryId = 4, CategoryName = "Education", Color = "#4357B4" },
                new Category { CategoryId = 5, CategoryName = "Finance", Color = "#4B505B" },
                new Category { CategoryId = 6, CategoryName = "Other", Color = "#757683" }

            );

            builder.Entity<Message>()
    .Property(x => x.DraftReceiverEmail)
    .HasMaxLength(256)
    .IsRequired(false);

            builder.Entity<Message>()
                .Property(x => x.DraftUpdatedDate)
                .IsRequired(false);
        }

    }
}
