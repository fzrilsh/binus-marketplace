namespace BinusMarketplace.Api.Data.Entities;

public class Notification
{
    public string IdNotification { get; set; } = string.Empty;
    public string IdRecipient { get; set; } = string.Empty;
    public string IdSender { get; set; } = string.Empty;
    public string IdProduct { get; set; } = string.Empty;
    public string IdComment { get; set; } = string.Empty;
    public string MessagePreview { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public bool Stsrc { get; set; }
    public DateTime Datein { get; set; }
    public string Userin { get; set; } = string.Empty;
    public User Recipient { get; set; } = null!;
    public User Sender { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public Comment Comment { get; set; } = null!;
}
