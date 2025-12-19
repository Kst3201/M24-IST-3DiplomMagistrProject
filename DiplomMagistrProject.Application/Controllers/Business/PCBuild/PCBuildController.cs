using DiplomMagistrProject.Application.ViewModels.Business;
using DiplomMagistrProject.Application.ViewModels.Business.PCs;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DiplomMagistrProject.Application.Controllers.Business.PCBuild
{
    public class PCBuildController : Controller
    {
        public IActionResult Index()
        {
            Console.WriteLine($"User.Name: {User.Identity?.Name}");
            Console.WriteLine($"User.Role: {User.FindFirst(ClaimsIdentity.DefaultRoleClaimType)?.Value}");
            Console.WriteLine($"User.IsInRole('admin'): {User.IsInRole("admin")}");
            return View(new PCBuildViewModel());
        }
    }
}
