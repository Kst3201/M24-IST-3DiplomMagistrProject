namespace DiplomMagistrProject.Application.Models.Components.RAMs
{
    public class RAMPriceEntity : DoubleValueScoredEntity
    {
        public int ID { get; set; }
        public List<RAMEntity> RAMs { get; set; } = new();
    }
}
