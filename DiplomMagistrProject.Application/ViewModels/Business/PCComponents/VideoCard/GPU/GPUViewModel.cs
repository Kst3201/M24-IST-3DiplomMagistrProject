using DiplomMagistrProject.Application.Services.VideoCard.GPU;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard.GPU
{
    public class GPUViewModel
    {
        [Required]
        public int ID { get; set; }
        [Required]
        public string Name { get; set;  } = string.Empty;
        [Required]
        public string Manufacturer { get; set; } = string.Empty;
        [Required]
        public string Model { get; set; } = string.Empty;
        [Required]
        public int BaseFrequency { get; set; }
        [Required]
        public int CountUniversalProcessors { get; set; }
        [Required]
        public int CountTexturerBlocks { get; set; }
        [Required]
        public int CountRasterizationBlocks { get; set; }
        [Required]
        public int CountRTCores { get; set; }
        [Required]
        public int CountTensorCores { get; set; }

        public GPUViewModel()
        {
            BaseFrequency = 0;
            CountUniversalProcessors = 0;
            CountTexturerBlocks = 0;
            CountRasterizationBlocks = 0;
            CountRTCores = 0;
            CountTensorCores = 0;
        }

        public GPUViewModel(GPUDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            BaseFrequency = dto.BaseFrequency;
            CountUniversalProcessors = dto.CountUniversalProcessors;
            CountTexturerBlocks = dto.CountTexturerBlocks;
            CountRasterizationBlocks = dto.CountRasterizationBlocks;
            CountRTCores = dto.CountRTCores;
            CountTensorCores = dto.CountTensorCores;
        }
    }
}
