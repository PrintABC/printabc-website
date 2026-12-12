using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PrintABC.Pages
{
    public class NotFoundModel : PageModel
    {
        public void OnGet()
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
        }
    }
}
