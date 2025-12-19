using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU
{
    public class CPUViewModel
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
        public string SocketName { get; set; } = string.Empty;
        [Required]
        public int CountCores { get; set; } = 0;
        [Required]
        public int CountThreads { get; set; } = 0;
        [Required]
        public int BaseFrequency { get; set; } = 0;
        [Required]
        public double Price { get; set; } = 0;
        [Required]
        public int RAMTypeID { get; set; }

        public CPUViewModel()
        {
        }

        public CPUViewModel(CPUDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            SocketName = dto.SocketName;
            CountCores = dto.CountCores;
            CountThreads = dto.CountThreads;
            BaseFrequency = dto.BaseFrequency;
            Price = dto.Price;
            RAMTypeID = dto.RAMTypeID;
        }
    }
}
