using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PrintABC.Pages
{
    //friendly 404 page (audit 12.12, item 24); the language comes from the original address, see UrlPathCultureProvider
    public class NotFoundModel : PageModel
    {
        public void OnGet()
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
        }
    }
}
