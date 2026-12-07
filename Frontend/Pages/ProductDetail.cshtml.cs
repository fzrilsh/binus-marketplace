using BinusMarketplace.WebClient.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BinusMarketplace.WebClient.Pages;

public class ProductDetailModel : PageModel
{
    public string ProductId { get; private set; } = string.Empty;

    public IActionResult OnGet(string id)
    {
        if (string.IsNullOrEmpty(Request.Cookies[SessionCookie.Name]))
        {
            return RedirectToPage("/Login");
        }

        ProductId = id;
        return Page();
    }
}
