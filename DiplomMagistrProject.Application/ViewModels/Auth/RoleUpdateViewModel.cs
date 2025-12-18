using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Auth
{
    public class RoleUpdateViewModel
    {
        public int ID { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public bool HasCreateItemRight { get; set; } = false;
        [Required]
        public bool HasRemoveItemRight { get; set; } = false;
        [Required]
        public bool HasCreateUserRight { get; set; } = false;
        [Required]
        public bool HasRemoveUserRight { get; set; } = false;
        [Required]
        public bool HasBanUserRight { get; set; } = false;
        [Required]
        public bool HasViewHiddenRight { get; set; } = false;
    }
}
