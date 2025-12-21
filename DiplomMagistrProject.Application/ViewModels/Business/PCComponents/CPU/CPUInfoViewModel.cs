using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU
{
    public class CPUInfoViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string SocketName { get; set; } = string.Empty;
        public int CountCores { get; set; } = 0;
        public ScoreCoefficiented CountCoresScore { get; set; } = null!;
        public int CountThreads { get; set;} = 0;
        public ScoreCoefficiented CountThreadsScore { get; set; } = null!;
        public int BaseFrequency { get; set; } = 0;
        public ScoreCoefficiented BaseFrequencyScore { get; set; } = null!;
        public int RAMTypeID { get; set;  }
        public ScoreCoefficiented RAMTypeScore { get; set; } = null!;
        public double Price { get; set; } = 0;
        public ScoreCoefficiented PriceScore { get; set; } = null!;
        public Score TotalScore { get; set; } = null!;
        public CPUInfoViewModel()
        {
            CountCoresScore = new ScoreCoefficiented(new Score(), 1);
            CountThreadsScore = new ScoreCoefficiented(new Score(), 1);
            BaseFrequencyScore = new ScoreCoefficiented(new Score(), 1);
            RAMTypeScore = new ScoreCoefficiented(new Score(), 1);
            PriceScore = new ScoreCoefficiented(new Score(), 1);
        }

        public CPUInfoViewModel(CPUDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            SocketName = dto.SocketName;
            CountCores = dto.CountCores;
            CountCoresScore = new ScoreCoefficiented(dto.CountCoresScore, 0.7);
            CountThreads = dto.CountThreads;
            CountThreadsScore = new ScoreCoefficiented(dto.CountThreadsScore, 0.6);
            BaseFrequency = dto.BaseFrequency;
            BaseFrequencyScore = new ScoreCoefficiented(dto.BaseFrequencyScore, 0.8);
            RAMTypeID = dto.RAMTypeID;
            RAMTypeScore = new ScoreCoefficiented(dto.RAMTypeScore, 0.5);
            Price = dto.Price;
            PriceScore = new ScoreCoefficiented(dto.PriceScore, 0.5);
            TotalScore = ReassessmentHelper.Help(CountCoresScore, CountThreadsScore, BaseFrequencyScore, RAMTypeScore);
        }
    }
}
