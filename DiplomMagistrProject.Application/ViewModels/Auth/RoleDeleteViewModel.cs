using DiplomMagistrProject.Application.Models.Auth;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Auth
{
    public class RoleDeleteViewModel
    {
        public RoleEntity SelectedRole { get; set; } = null!;

        public List<RoleEntity> Roles { get; set; } = null!;

    }
}
