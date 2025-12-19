using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.RAMs;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Services.RAM
{
    public class RAMDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public int RAMTypeID { get; }
        public Score RAMTypeScore { get; }
        public int SingleModuleCapacity { get; }
        public Score SingleModuleCapacityScore { get; }
        public int CountModules { get; }
        public Score CountModulesScore { get; }
        public int Frequency { get; }
        public Score FrequencyScore { get; }
        public double Price { get; }
        public Score PriceScore { get; }

        public RAMDTO(RAMEntity ram)
        {
            ID = ram.ID;
            Name = ram.Name;
            Manufacturer = ram.Manufacturer;
            Model = ram.Model;
            RAMTypeID = ram.RAMTypeID;
            RAMTypeScore = GetScore(ram.RAMType);
            SingleModuleCapacity = ram.SingleModuleCapacity.Value;
            SingleModuleCapacityScore = GetScore(ram.SingleModuleCapacity);
            CountModules = ram.CountModules.Value;
            CountModulesScore = GetScore(ram.CountModules);
            Frequency = ram.Frequency.Value;
            FrequencyScore = GetScore(ram.Frequency);
            Price = ram.Price.Value;
            PriceScore = GetScore(ram.Price);
        }

        public RAMDTO(int id, string name, string manufacturer, string model, int ramTypeID, int singleModuleCapacity, int countModules, int frequency, double price)
        {
            ID = id;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            RAMTypeID = ramTypeID;
            RAMTypeScore = new Score();
            SingleModuleCapacity = singleModuleCapacity;
            SingleModuleCapacityScore = new Score();
            CountModules = countModules;
            CountModulesScore = new Score();
            Frequency = frequency;
            FrequencyScore = new Score();
            Price = price;
            PriceScore = new Score();
        }

        private Score GetScore(ScoredEntity entity)
        {
            return new Score(entity.ScoreOne, entity.ScoreTwo, entity.ScoreThree, entity.ScoreFour, entity.ScoreFive);
        }
    }
}
