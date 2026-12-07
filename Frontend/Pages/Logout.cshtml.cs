using BinusMarketplace.WebClient.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BinusMarketplace.WebClient.Pages;

public class LogoutModel : PageModel
{
    public IActionResult OnGet()
    {
        Response.Cookies.Delete(SessionCookie.Name);
        Response.Cookies.Delete(SessionCookie.UserIdName);
        Response.Cookies.Delete(SessionCookie.UsernameName);
        Response.Cookies.Delete(SessionCookie.FullNameName);
        Response.Cookies.Delete(SessionCookie.AvatarName);
        return RedirectToPage("/Login");
    }
}
