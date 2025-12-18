
namespace DiplomMagistrProject.Application.Models.Motherboard
{
    public class MBRAMValueEntity : IntValueScoredEntity
    {
        public int ID { get; set; }

        public List<MotherboardEntity> Motherboards { get; set; } = [];
    }
}
