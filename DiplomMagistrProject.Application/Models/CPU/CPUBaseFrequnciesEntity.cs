namespace DiplomMagistrProject.Application.Models.Components.CPU
{
    public class CPUBaseFrequnciesEntity : IntValueScoredEntity
    {
        public int ID { get; set; }

        public List<CPUEntity> CPUs { get; set; } = [];
    }
}
