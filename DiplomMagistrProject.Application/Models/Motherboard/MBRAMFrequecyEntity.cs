namespace DiplomMagistrProject.Application.Models.Components.Motherboard
{
    public class MBRAMFrequecyEntity : IntValueScoredEntity
    {
        public int ID { get; set;}
        public List<MotherboardEntity> Motherboards { get; set; } = [];
    }
}
