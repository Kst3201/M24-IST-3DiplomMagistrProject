using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.Models.Components.Motherboard;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.Models.Components.RAMs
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
