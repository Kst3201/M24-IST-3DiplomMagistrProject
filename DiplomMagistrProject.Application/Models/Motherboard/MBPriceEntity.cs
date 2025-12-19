namespace DiplomMagistrProject.Application.Models.Components.Motherboard
{
    public class MBPriceEntity : DoubleValueScoredEntity
    {
        public int ID { get; set; }
        public List<MotherboardEntity> Motherboards { get; set; } = new();
    }
}
