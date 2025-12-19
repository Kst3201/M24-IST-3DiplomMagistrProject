namespace DiplomMagistrProject.Application.Models.Components.CPU
{
    public class CPUPriceEntity : DoubleValueScoredEntity
    {
        public int ID { get; set; }
        public List<CPUEntity> CPUs { get; set; } = new();
    }
}
