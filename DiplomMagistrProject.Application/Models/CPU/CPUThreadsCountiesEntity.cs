namespace DiplomMagistrProject.Application.Models.CPU
{
    public class CPUThreadsCountiesEntity : IntValueScoredEntity
    {
        public int ID { get; set; }

        public List<CPUEntity> CPUs { get; set; } = [];
    }
}
