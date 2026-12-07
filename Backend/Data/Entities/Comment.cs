namespace BinusMarketplace.Api.Data.Entities;

public class Comment
{
    public string IdComment { get; set; } = string.Empty;
    public string IdProduct { get; set; } = string.Empty;
    public string IdUser { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool Stsrc { get; set; }
    public DateTime Datein { get; set; }
    public string Userin { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
