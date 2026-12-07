using BinusMarketplace.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BinusMarketplace.Api.Data.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("TrProductImage");
        builder.HasKey(x => x.IdProductImage);
        builder.Property(x => x.IdProductImage).HasMaxLength(36).IsRequired();
        builder.Property(x => x.IdProduct).HasMaxLength(36).IsRequired();
        builder.Property(x => x.ImageUrl).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Userin).HasMaxLength(36).IsRequired();
        builder.HasOne(x => x.Product)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.IdProduct)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.IdProduct, x.SortOrder });
    }
}
