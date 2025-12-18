using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Business.PCComponents
{
    public class ComponentsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
