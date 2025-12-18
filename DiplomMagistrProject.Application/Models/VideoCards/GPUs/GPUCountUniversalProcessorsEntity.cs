
namespace DiplomMagistrProject.Application.Models.VideoCards.GPUs
{
    public class GPUCountUniversalProcessorsEntity : IntValueScoredEntity
    {
        public int ID { get; set; }

        public List<GPUEntity> GPUs { get; set; } = [];
    }
}
