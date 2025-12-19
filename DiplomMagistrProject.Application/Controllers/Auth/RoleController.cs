using DiplomMagistrProject.Application.Services.Auth;
using DiplomMagistrProject.Application.ViewModels.Auth;
using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Auth
{
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> Add(RoleAddViewModel viewModel)
        {

            return View();
        }

        public async Task<IActionResult> Update(RoleUpdateViewModel viewModel)
        {
            return View();
        }

        public async Task<IActionResult> Delete(RoleDeleteViewModel viewModel)
        {
            return View();
        }
    }
}
