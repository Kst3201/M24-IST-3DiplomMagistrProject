using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.Drive
{
    public class DriveViewModel
    {
        [Required]
        public int ID { get; set; } = 0;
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
        public double Price { get; set; } = 0;
        [Required]
        public string ConnectionInterface { get; set; } = string.Empty;

        public DriveViewModel()
        {
        }

        public DriveViewModel(DriveDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            Capacity = dto.Capacity;
            SpeedData = dto.SpeedData;
            Price = dto.Price;
            ConnectionInterface = dto.ConnectionInterface;
        }

    }
}
