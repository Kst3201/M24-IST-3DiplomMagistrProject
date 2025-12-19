using DiplomMagistrProject.Application.Models.Components.RAMs;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.CPU
{
    public class CPUAddViewModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Manufacturer { get; set; } = string.Empty;
        [Required]
        public string Model { get; set; } = string.Empty;
        [Required]
        public string SocketName { get; set; } = string.Empty;
        [Required]
        public List<string> SocketNames { get; set; } = new();
        [Required]
        public int CountCores { get; set; } = 0;
        [Required]
        public int CountThreads { get; set; } = 0;
        [Required]
        public int BaseFrequency { get; set; } = 0;
        [Required]
        public int RAMTypeID { get; set; }
        [Required]
        public RAMTypeEntity? RAMType { get; set; }
        [Required]
        public List<RAMTypeEntity> RAMTypes { get; set; } = new();


    }
}
