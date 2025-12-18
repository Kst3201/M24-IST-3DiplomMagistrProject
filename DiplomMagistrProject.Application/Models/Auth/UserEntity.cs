using DiplomMagistrProject.Application.Models.PersonalComputer;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.Models.Auth
{
    public class UserEntity
    {
        public int ID { get; set; }
        [Required]
        public string Login { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        public DateTime? DateRegist { get; set; }
        public DateTime? DateLastVisit { get; set; }
        public int RoleID { get; set; }
        public RoleEntity Role { get; set; } = null!;

        public List<HistoryPCEntity> HistoryPCs { get; set; } = [];
    }
}
