using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.Motherboard;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Motherboard
{
    public class MotherboardInfoViewModel
    {
        private const double RAMTYPECOEFF = 0.5;
        private const double RAMCOUNTSLOTSCOEFF = 0.7;
        private const double RAMMAXVALUECOEFF = 0.6;
        private const double RAMMAXFREQUENCYCOEFF = 0.6;
        private const double COUNTPCIEX16SLOTSCOEFF = 0.3;
        private const double COUNTM2SLOTSCOEFF = 0.3;
        private const double COUNTSATASLOTSCOEFF = 0.2;
        private const double PRICECOEFF = 0.5;

        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Socket { get; set; } = string.Empty;
        public int RAMTypeID { get; set; }
        public ScoreCoefficiented RAMTypeScore { get; set; } = null!;
        public int RAMCountSlots { get; set; }
        public ScoreCoefficiented RAMCountSlotsScore { get; set; } = null!;
        public int MaxRAMValue { get; set; }
        public ScoreCoefficiented MaxRAMValueScore { get; set; } = null!;
        public int MaxRAMFrequency { get; set; }
        public ScoreCoefficiented MaxRAMFrequencyScore { get; set; } = null!;
        public string PCIEInterface { get; set; } = string.Empty;
        public int CountPCIEX16Slots { get; set; }
        public ScoreCoefficiented CountPCIEX16SlotsScore { get; set; } = null!;
        public int CountM2Slots { get; set; }
        public ScoreCoefficiented CountM2SlotsScore { get; set; } = null!;
        public int CountSATASlots { get; set; }
        public double Price { get; set; }
        public ScoreCoefficiented PriceScore { get; set; } = null!;
        public ScoreCoefficiented CountSATASlotsScore { get; set; } = null!;
        public Score TotalScore { get; set; } = null!;

        public MotherboardInfoViewModel()
        {
            RAMTypeScore = new ScoreCoefficiented(new Score(), 1);
            RAMCountSlotsScore = new ScoreCoefficiented(new Score(), 1);
            MaxRAMValueScore = new ScoreCoefficiented(new Score(), 1);
            MaxRAMFrequencyScore = new ScoreCoefficiented(new Score(), 1);
            CountPCIEX16SlotsScore = new ScoreCoefficiented(new Score(), 1);
            CountM2SlotsScore = new ScoreCoefficiented(new Score(), 1);
            CountSATASlotsScore = new ScoreCoefficiented(new Score(), 1);
            PriceScore = new ScoreCoefficiented(new Score(), 1);
            TotalScore = new Score();
        }

        public MotherboardInfoViewModel(MotherboardDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            Size = dto.Size;
            Socket = dto.Socket;
            RAMTypeID = dto.RAMTypeID;
            RAMTypeScore = new ScoreCoefficiented(dto.RAMTypeScore, RAMTYPECOEFF);
            RAMCountSlots = dto.RAMCountSlots;
            RAMCountSlotsScore = new ScoreCoefficiented(dto.RAMCountSlotsScore, RAMCOUNTSLOTSCOEFF);
            MaxRAMValue = dto.MaxRAMValue;
            MaxRAMValueScore = new ScoreCoefficiented(dto.MaxRAMValueScore, RAMMAXVALUECOEFF);
            MaxRAMFrequency = dto.MaxRAMFrequency;
            MaxRAMFrequencyScore = new ScoreCoefficiented(dto.MaxRAMFrequencyScore, RAMMAXFREQUENCYCOEFF);
            CountPCIEX16Slots = dto.CountPCIEX16Slots;
            CountPCIEX16SlotsScore = new ScoreCoefficiented(dto.CountPCIEX16SlotsScore, COUNTPCIEX16SLOTSCOEFF);
            CountM2Slots = dto.CountM2Slots;
            CountM2SlotsScore = new ScoreCoefficiented(dto.CountM2SlotsScore, COUNTM2SLOTSCOEFF);
            CountSATASlots = dto.CountSATASlots;
            CountSATASlotsScore = new ScoreCoefficiented(dto.CountSATASlotsScore, COUNTSATASLOTSCOEFF);
            Price = dto.Price;
            PriceScore = new ScoreCoefficiented(dto.PriceScore, PRICECOEFF);
            TotalScore = ReassessmentHelper.Help(RAMTypeScore, RAMCountSlotsScore, MaxRAMValueScore, MaxRAMFrequencyScore,
                CountPCIEX16SlotsScore, CountM2SlotsScore, CountSATASlotsScore);
        }

    }
}
