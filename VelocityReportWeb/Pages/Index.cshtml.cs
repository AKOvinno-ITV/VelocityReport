using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace VelocityReportWeb.Pages;

public class IndexModel : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/BankDeposit");
}
