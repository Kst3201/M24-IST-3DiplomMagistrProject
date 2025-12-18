
namespace DiplomMagistrProject.Application.Models.Motherboard
{
    public class MBCountM2SlotsEntity : IntValueScoredEntity
    {
        public int ID { get; set; }

        public List<MotherboardEntity> Motherboards { get; set; } = [];
    }
}
