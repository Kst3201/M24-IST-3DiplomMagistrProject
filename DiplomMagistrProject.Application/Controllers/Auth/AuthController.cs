using DiplomMagistrProject.Application.Models.Auth;
using DiplomMagistrProject.Application.Services.Auth;
using DiplomMagistrProject.Application.ViewModels.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Npgsql.TypeMapping;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DiplomMagistrProject.Application.Controllers.Auth
{
    public class AuthController : Controller
    {
        private readonly IUserService _userService;

        public AuthController(IUserService service)
        {
            _userService = service;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            UserRegistViewModel viewModel = new UserRegistViewModel();
            viewModel.RoleList = (await _userService.GetRolesForRegist()).ToList();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async  Task<IActionResult> Register(UserRegistViewModel viewModel)
        {
            var isRegisted = await _userService.Register(viewModel.Login, viewModel.Password, viewModel.RoleID);
            if (!isRegisted)
            {
                ViewBag.Error = "Пользователь с таким kогином уже существует";
                return View(viewModel);
            }
            //var user = await _userService.Login(viewModel.Login, viewModel.Password);
            //if (user == null)
            //{
            //    ViewBag.Error = $"Не удалось зарегистрировать пользователя с таким логином: {viewModel.Login}";
            //    return View();
            //}
            //SetDataToHTTPContext(user);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            UserLoginViewModel viewModel = new UserLoginViewModel();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLoginViewModel viewModel)
        {
            Console.WriteLine($"userLogin: {viewModel.Login}");
            Console.WriteLine($"userPassword: {viewModel.Password}");
            if (ModelState.IsValid)
            {
                var user = await _userService.Login(viewModel.Login, viewModel.Password);
                if (user == null)
                {
                    ViewBag.Error = "Неверный логин и/или пароль";
                    return View(viewModel);
                }
                await SetDataToHTTPContext(user);
                return RedirectToAction("Index", "PCBuild");
            }
            else
            {
                ModelState.AddModelError("", "Некорректный логин и/или пароль");
            }
            return View(viewModel);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        private async Task SetDataToHTTPContext(UserEntity user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimsIdentity.DefaultNameClaimType, user.Login),
                new Claim(ClaimsIdentity.DefaultRoleClaimType, user.Role.Name)
            };
            ClaimsIdentity id = new ClaimsIdentity(claims, "ApplicationCookie", ClaimsIdentity.DefaultNameClaimType,
                ClaimsIdentity.DefaultRoleClaimType);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(id));
        }
    }
}
