namespace DiplomMagistrProject.Application.Models.Components.CPU
{
    public class CPUCoreCountiesEntity : IntValueScoredEntity
    {
        public int ID { get; set; }

        public List<CPUEntity> CPUs { get; set; } = [];
    }
}
