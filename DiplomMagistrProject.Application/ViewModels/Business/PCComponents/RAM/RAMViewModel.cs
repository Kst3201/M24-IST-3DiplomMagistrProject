using DiplomMagistrProject.Application.Services.RAM;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM
{
    public class RAMViewModel
    {
        [Required]
        public int ID { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Manufacturer { get; set; } = string.Empty;
        [Required]
        public string Model { get; set; } = string.Empty;
        [Required]
        public int RAMTypeID { get; set; }
        [Required]
        public int SingleModuleCapacity { get; set; }
        [Required]
        public int CountModules { get; set; }
        [Required]
        public int Frequency { get; set; }
        [Required]
        public double Price { get; set; }

        public RAMViewModel()
        {
            ID = 0;
            SingleModuleCapacity = 0;
            CountModules = 0;
            Frequency = 0;
            Price = 0;
        }

        public RAMViewModel(RAMDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            RAMTypeID = dto.RAMTypeID;
            SingleModuleCapacity = dto.SingleModuleCapacity;
            CountModules = dto.CountModules;
            Frequency = dto.Frequency;
            Price = dto.Price;
        }

    }
}
