using DiplomMagistrProject.Application.Models.Components.Drives;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.Drive
{
    public class DriveAddViewModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Manufacturer { get; set; } = string.Empty;
        [Required]
        public string Model { get; set; } = string.Empty;
        [Required]
        public int Capacity { get; set; } = 0;
        [Required]
        public int SpeedData { get; set; } = 0;
        [Required]
        public string ConnectorInterface { get; set; } = string.Empty;
        public List<DriveConnectionInterfaceEntity> ConnectionInterfaces { get; set; } = new();

    }
}
