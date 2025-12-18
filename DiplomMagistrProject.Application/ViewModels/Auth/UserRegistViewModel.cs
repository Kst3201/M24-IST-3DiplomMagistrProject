using DiplomMagistrProject.Application.Models.Auth;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Auth
{
    public class UserRegistViewModel
    {
        [Required]
        public string Login { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        [Required]
        public int RoleID { get; set; } = 0;
        public List<RoleEntity> RoleList { get; set; } = new();

    }
}
