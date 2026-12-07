namespace BinusMarketplace.Api.Data.Entities;

public class ProductImage
{
    public string IdProductImage { get; set; } = string.Empty;
    public string IdProduct { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool Stsrc { get; set; }
    public DateTime Datein { get; set; }
    public string Userin { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;
}
