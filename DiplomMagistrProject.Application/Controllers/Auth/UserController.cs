using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Auth
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
