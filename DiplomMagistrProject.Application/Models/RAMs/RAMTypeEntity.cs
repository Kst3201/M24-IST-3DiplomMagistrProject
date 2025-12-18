using DiplomMagistrProject.Application.Models.CPU;
using DiplomMagistrProject.Application.Models.Motherboard;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.Models.RAMs
{
    public class RAMTypeEntity : ScoredEntity, IEntityWithName
    {
        public int ID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public List<CPUEntity> CPUs { get; set; } = [];

        public List<MotherboardEntity> Motherboards { get; set; } = [];

        public List<RAMEntity> RAMs { get; set; } = [];
    }
}
