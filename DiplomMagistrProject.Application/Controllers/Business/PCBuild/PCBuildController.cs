using DiplomMagistrProject.Application.ViewModels.Business;
using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Business.PCBuild
{
    public class PCBuildController : Controller
    {
        public IActionResult Index()
        {
            return View(new PCBuildViewModel());
        }
    }
}
