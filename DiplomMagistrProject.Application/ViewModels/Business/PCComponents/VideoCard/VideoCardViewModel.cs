using DiplomMagistrProject.Application.Services.VideoCard;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard
{
    public class VideoCardViewModel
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
        public int GPUID { get; set; }
        [Required]
        public string PCIEInterface { get; set; } = string.Empty;
        [Required]
        public int CountPCIELines { get; set; }
        [Required]
        public int RecommendedBlockPower { get; set; }
        [Required]
        public int CountPinsAdditionalPower { get; set; }
        [Required]
        public int CapacityVideoMemory { get; set; }
        [Required]
        public int MaxThroughputCapacity { get; set; }
        [Required]
        public int MemoryFrequency { get; set; }
        [Required]
        public int CountMonitors { get; set; }
        [Required]
        public double Price { get; set; }

        public VideoCardViewModel()
        {
            ID = 0;
            GPUID = 0;
            CountPCIELines = 0;
            RecommendedBlockPower = 0;
            CountPinsAdditionalPower = 0;
            CapacityVideoMemory = 0;
            MaxThroughputCapacity = 0;
            MemoryFrequency = 0;
            CountMonitors = 0;
            Price = 0;
        }

        public VideoCardViewModel(VideoCardDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            GPUID = dto.GPUID;
            PCIEInterface = dto.PCIEInterface;
            CountPCIELines = dto.CountPCIELines;
            RecommendedBlockPower = dto.RecommendedBlockPower;
            CountPinsAdditionalPower = dto.CountPinsAdditionalPower;
            CapacityVideoMemory = dto.CapacityVideoMemory;
            MaxThroughputCapacity = dto.MaxThroughputCapacity;
            MemoryFrequency = dto.MemoryFrequency;
            CountMonitors = dto.CountMonitors;
            Price = dto.Price;
        }

    }
}
