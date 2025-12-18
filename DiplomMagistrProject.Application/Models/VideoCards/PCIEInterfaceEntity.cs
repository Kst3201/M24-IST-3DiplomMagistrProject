using DiplomMagistrProject.Application.Models.Motherboard;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.Models.VideoCards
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
