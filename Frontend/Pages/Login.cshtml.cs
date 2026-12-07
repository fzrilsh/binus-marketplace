using BinusMarketplace.WebClient.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BinusMarketplace.WebClient.Pages;

public class LoginModel : PageModel
{
    public IActionResult OnGet()
    {
        if (!string.IsNullOrEmpty(Request.Cookies[SessionCookie.Name]))
        {
            return RedirectToPage("/Index");
        }

        return Page();
    }
}
