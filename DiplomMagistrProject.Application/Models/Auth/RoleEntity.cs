using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.Models.Auth
{
    public class RoleEntity
    {

        public int ID { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public List<UserEntity> Users { get; set; } = [];

    }
}
