using DiplomMagistrProject.Application.Models.Auth;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Auth
{
    public class UserLoginViewModel
    {
        [Required]
        public string Login { get; set; } = null!;
        [Required]

        public string Password { get; set; } = null!;

        public UserLoginViewModel()
        {
            Login = string.Empty;
            Password = string.Empty;
        }
    }
}
