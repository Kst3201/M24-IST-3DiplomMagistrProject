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

        public int ID { get; }
        public string Name { get; } = string.Empty;
        public string Manufacturer { get; } = string.Empty;
        public string Model { get; } = string.Empty;
        public string Size { get; } = string.Empty;
        public string Socket { get; } = string.Empty;
        public int RAMTypeID { get; }
        public ScoreCoefficiented RAMTypeScore { get; }
        public int RAMCountSlots { get; }
        public ScoreCoefficiented RAMCountSlotsScore { get; }
        public int MaxRAMValue { get; }
        public ScoreCoefficiented MaxRAMValueScore { get; }
        public int MaxRAMFrequency { get; }
        public ScoreCoefficiented MaxRAMFrequencyScore { get; }
        public string PCIEInterface { get; } = string.Empty;
        public int CountPCIEX16Slots { get; }
        public ScoreCoefficiented CountPCIEX16SlotsScore { get; }
        public int CountM2Slots { get; }
        public ScoreCoefficiented CountM2SlotsScore { get; }
        public int CountSATASlots { get; }
        public double Price { get; }
        public ScoreCoefficiented PriceScore { get; }
        public ScoreCoefficiented CountSATASlotsScore { get; }
        public Score TotalScore { get; }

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
            PriceScore = new ScoreCoefficiented(dto.PriceScore, PRICECOEFF);
            TotalScore = ReassessmentHelper.Help(RAMTypeScore, RAMCountSlotsScore, MaxRAMValueScore, MaxRAMFrequencyScore,
                CountPCIEX16SlotsScore, CountM2SlotsScore, CountSATASlotsScore, PriceScore);
        }

    }
}
