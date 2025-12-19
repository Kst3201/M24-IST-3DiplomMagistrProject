using DiplomMagistrProject.Application.Models.Components.Motherboard;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.Models.Components.VideoCards
{
    public class PCIEInterfaceEntity : IEntityWithName
    {
        public int ID { get; set; }

        [Required]
        public string? Name { get; set; }

        public List<MotherboardEntity> Motherboards { get; set; } = [];
        public List<VideoCardEntity> VideoCards { get; set; } = [];
    }
}
