using BinusMarketplace.WebClient.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BinusMarketplace.WebClient.Pages;

public class CreateListingModel : PageModel
{
    public IActionResult OnGet()
    {
        if (string.IsNullOrEmpty(Request.Cookies[SessionCookie.Name]))
        {
            return RedirectToPage("/Login");
        }

        return Page();
    }
}
