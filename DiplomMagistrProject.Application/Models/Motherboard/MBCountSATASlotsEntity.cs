
namespace DiplomMagistrProject.Application.Models.Motherboard
{
    public class MBCountSATASlotsEntity : IntValueScoredEntity
    {
        public int ID { get; set; }

        public List<MotherboardEntity> Motherboards { get; set; } = [];
    }
}
