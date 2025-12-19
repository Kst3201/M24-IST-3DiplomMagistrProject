using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.RAM;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM
{
    public class RAMInfoViewModel
    {
        private const double RAMTYPECOEFF = 0.6;
        private const double SINGLEMODULECAPACITYCOEFF = 0.8;
        private const double COUNTMODULESCOEFF = 0.3;
        private const double FREQUENCYSCOEFF = 0.7;
        private const double PRICECOEFF = 0.5;

        public int ID { get; }
        public string Name { get; } = string.Empty;
        public string Manufacturer { get; } = string.Empty;
        public string Model { get; } = string.Empty;
        public int RAMTypeID { get; }
        public ScoreCoefficiented RAMTypeScore { get; }
        public int SingleModuleCapacity { get; }
        public ScoreCoefficiented SingleModuleCapacityScore { get; }
        public int CountModules { get; }
        public ScoreCoefficiented CountModulesScore { get; }
        public int Frequency { get; }
        public ScoreCoefficiented FrequencyScore { get; }
        public double Price { get; }
        public ScoreCoefficiented PriceScore { get; }
        public Score TotalScore { get; }

        public RAMInfoViewModel(RAMDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            RAMTypeID = dto.RAMTypeID;
            RAMTypeScore = new ScoreCoefficiented(dto.RAMTypeScore, RAMTYPECOEFF);
            SingleModuleCapacity = dto.SingleModuleCapacity;
            SingleModuleCapacityScore = new ScoreCoefficiented(dto.SingleModuleCapacityScore, SINGLEMODULECAPACITYCOEFF);
            CountModules = dto.CountModules;
            CountModulesScore = new ScoreCoefficiented(dto.CountModulesScore, COUNTMODULESCOEFF);
            Frequency = dto.Frequency;
            FrequencyScore = new ScoreCoefficiented(dto.FrequencyScore, FREQUENCYSCOEFF);
            Price = dto.Price;
            PriceScore = new ScoreCoefficiented(dto.PriceScore, PRICECOEFF);
            TotalScore = ReassessmentHelper.Help(RAMTypeScore, SingleModuleCapacityScore, CountModulesScore, FrequencyScore, PriceScore);
        }
    }
}
