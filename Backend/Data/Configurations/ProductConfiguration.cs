using BinusMarketplace.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinusMarketplace.Api.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("MsProduct");
        builder.HasKey(x => x.IdProduct);
        builder.Property(x => x.IdProduct).HasMaxLength(36).IsRequired();
        builder.Property(x => x.IdSeller).HasMaxLength(36).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Price).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.Userin).HasMaxLength(36).IsRequired();
        builder.Property(x => x.Userup).HasMaxLength(36);
        builder.HasOne(x => x.Seller)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.IdSeller)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.IdSeller);
        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => new { x.IsSold, x.Stsrc });
    }
}
