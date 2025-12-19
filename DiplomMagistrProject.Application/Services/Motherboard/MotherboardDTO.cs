using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.Motherboard;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Services.Motherboard
{
    public class MotherboardDTO
    {
        public int ID { get; }
        public string Name { get; } = string.Empty;
        public string Manufacturer { get; } = string.Empty;
        public string Model { get; } = string.Empty;
        public string Size { get; } = string.Empty;
        public string Socket { get; } = string.Empty;
        public int RAMTypeID { get; }
        public Score RAMTypeScore { get; }
        public int RAMCountSlots { get; }
        public Score RAMCountSlotsScore { get; }
        public int MaxRAMValue { get; }
        public Score MaxRAMValueScore { get; }
        public int MaxRAMFrequency { get; }
        public Score MaxRAMFrequencyScore { get; }
        public string PCIEInterface { get; } = string.Empty;
        public int CountPCIEX16Slots { get; }
        public Score CountPCIEX16SlotsScore { get; }

        public int CountM2Slots { get; }
        public Score CountM2SlotsScore { get; }
        public int CountSATASlots { get; }
        public Score CountSATASlotsScore { get; }
        public double Price { get; }
        public Score PriceScore { get; }

        public MotherboardDTO()
        {
            RAMTypeScore = new Score();
            RAMCountSlotsScore = new Score();
            MaxRAMValueScore = new Score();
            MaxRAMFrequencyScore = new Score();
            CountPCIEX16SlotsScore = new Score();
            CountM2SlotsScore = new Score();
            CountSATASlotsScore = new Score();
            PriceScore = new Score();
        }

        public MotherboardDTO(MotherboardEntity mb)
        {
            ID = mb.ID;
            Name = mb.Name;
            Manufacturer = mb.Manufacturer;
            Model = mb.Model;
            Size = mb.Size.Name;
            Socket = mb.Socket.Name;
            RAMTypeID = mb.RAMTypeID;
            RAMTypeScore = GetScore(mb.RAMType);
            RAMCountSlots = mb.RAMCountSlots.Value;
            RAMCountSlotsScore = GetScore(mb.RAMCountSlots);
            MaxRAMValue = mb.MaxRAMValue.Value;
            MaxRAMValueScore = GetScore(mb.MaxRAMValue);
            MaxRAMFrequency = mb.MaxRAMFrequecy.Value;
            MaxRAMFrequencyScore = GetScore(mb.MaxRAMFrequecy);
            PCIEInterface = mb.PCIEInterface.Name ?? string.Empty;
            CountPCIEX16Slots = mb.CountPCIEX16Slots.Value;
            CountPCIEX16SlotsScore = GetScore(mb.CountPCIEX16Slots);
            CountM2Slots = mb.CountM2Slots.Value;
            CountM2SlotsScore = GetScore(mb.CountM2Slots);
            CountSATASlots = mb.CountSATASlots.Value;
            CountSATASlotsScore = GetScore(mb.CountSATASlots);
            Price = mb.Price.Value;
            PriceScore = GetScore(mb.Price);
        }

        public MotherboardDTO(int iD, string name, string manufacturer, string model, string size, string socket, int rAMTypeID,
            int rAMCountSlots, int maxRAMValue, int maxRAMFrequency, string pCIEInterface, int countPCIEX16Slots, int countM2Slots, int countSATASlots, double price)
        {
            ID = iD;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            Size = size;
            Socket = socket;
            RAMTypeID = rAMTypeID;
            RAMCountSlots = rAMCountSlots;
            MaxRAMValue = maxRAMValue;
            MaxRAMFrequency = maxRAMFrequency;
            PCIEInterface = pCIEInterface;
            CountPCIEX16Slots = countPCIEX16Slots;
            CountM2Slots = countM2Slots;
            CountSATASlots = countSATASlots;
            Price = price;
            RAMTypeScore = new Score();
            RAMCountSlotsScore = new Score();
            MaxRAMValueScore = new Score();
            MaxRAMFrequencyScore = new Score();
            CountPCIEX16SlotsScore = new Score();
            CountM2SlotsScore = new Score();
            CountSATASlotsScore = new Score();
            PriceScore = new Score();
        }

        private Score GetScore(ScoredEntity entity)
        {
            return new Score(entity.ScoreOne, entity.ScoreTwo, entity.ScoreThree, entity.ScoreFour, entity.ScoreFive);
        }
    }
}
