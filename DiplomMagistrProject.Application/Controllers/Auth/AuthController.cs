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
        private static List<RoleEntity> _cachedRoles; // Статическое кэширование ролей
        private static readonly object _lock = new object();
        private static DateTime _lastCacheTime = DateTime.MinValue;

        public AuthController(IUserService service)
        {
            _userService = service;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            UserRegistViewModel viewModel = new UserRegistViewModel();

            // Кэшируем роли на 5 минут
            if (_cachedRoles == null || DateTime.UtcNow - _lastCacheTime > TimeSpan.FromMinutes(5))
            {
                lock (_lock)
                {
                    if (_cachedRoles == null || DateTime.UtcNow - _lastCacheTime > TimeSpan.FromMinutes(5))
                    {
                        _cachedRoles = _userService.GetRolesForRegist().Result.ToList();
                        _lastCacheTime = DateTime.UtcNow;
                    }
                }
            }

            viewModel.RoleList = _cachedRoles;
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserRegistViewModel viewModel)
        {
            // Не грузим роли при POST-запросе
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var isRegistered = await _userService.Register(viewModel.Login, viewModel.Password, viewModel.RoleID);
            if (!isRegistered)
            {
                ViewBag.Error = "Пользователь с таким логином уже существует";
                return View(viewModel);
            }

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
