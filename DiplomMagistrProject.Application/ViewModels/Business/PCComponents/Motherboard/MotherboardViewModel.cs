using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.Motherboard;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Motherboard
{
    public class MotherboardViewModel
    {
        public int ID { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Manufacturer { get; set; } = string.Empty;

        [Required]
        public string Model { get; set; } = string.Empty;

        [Required]
        public string Size { get; set; } = string.Empty;

        [Required]
        public string Socket { get; set; } = string.Empty;

        [Required]
        public int RAMTypeID { get; set; }

        [Required]
        public int RAMCountSlots { get; set; }

        [Required]
        public int MaxRAMValue { get; set; }

        [Required]
        public int MaxRAMFrequency { get; set; }

        [Required]
        public string PCIEInterface { get; set; } = string.Empty;

        [Required]
        public int CountPCIEX16Slots { get; set; }

        [Required]
        public int CountM2Slots { get; set; }

        [Required]
        public int CountSATASlots { get; set; }
        [Required]
        public double Price { get; set; }

        public MotherboardViewModel()
        {
        }

        public MotherboardViewModel(MotherboardDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            Size = dto.Size;
            Socket = dto.Socket;
            RAMTypeID = dto.RAMTypeID;
            RAMCountSlots = dto.RAMCountSlots;
            MaxRAMValue = dto.MaxRAMValue;
            MaxRAMFrequency = dto.MaxRAMFrequency;
            PCIEInterface = dto.PCIEInterface;
            CountPCIEX16Slots = dto.CountPCIEX16Slots;
            CountM2Slots = dto.CountM2Slots;
            CountSATASlots = dto.CountSATASlots;
            Price = dto.Price;
        }
    }
}
