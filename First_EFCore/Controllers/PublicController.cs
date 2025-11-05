using Microsoft.AspNetCore.Mvc;

namespace First_EFCore.Web.Controllers
{
    public class PublicController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
