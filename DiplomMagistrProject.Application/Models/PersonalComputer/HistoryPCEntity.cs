using DiplomMagistrProject.Application.Models.Auth;

namespace DiplomMagistrProject.Application.Models.PersonalComputer
{
    public class HistoryPCEntity
    {
        public int ID { get; set; }
        public int PCID { get; set; }
        public PCEntity PC { get; set; } = null!;
        public int UserID { get; set; }
        public UserEntity User { get; set; } = null!;
        public DateTime DateUpgrade { get; set; }
    }
}
