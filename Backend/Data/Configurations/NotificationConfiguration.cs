using BinusMarketplace.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinusMarketplace.Api.Data.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("TrNotification");
        builder.HasKey(x => x.IdNotification);
        builder.Property(x => x.IdNotification).HasMaxLength(36).IsRequired();
        builder.Property(x => x.IdRecipient).HasMaxLength(36).IsRequired();
        builder.Property(x => x.IdSender).HasMaxLength(36).IsRequired();
        builder.Property(x => x.IdProduct).HasMaxLength(36).IsRequired();
        builder.Property(x => x.IdComment).HasMaxLength(36).IsRequired();
        builder.Property(x => x.MessagePreview).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Userin).HasMaxLength(36).IsRequired();
        builder.HasOne(x => x.Recipient)
            .WithMany(x => x.ReceivedNotifications)
            .HasForeignKey(x => x.IdRecipient)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Sender)
            .WithMany(x => x.SentNotifications)
            .HasForeignKey(x => x.IdSender)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Product)
            .WithMany(x => x.Notifications)
            .HasForeignKey(x => x.IdProduct)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Comment)
            .WithMany(x => x.Notifications)
            .HasForeignKey(x => x.IdComment)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.IdRecipient, x.IsRead, x.Datein });
    }
}
