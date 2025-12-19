using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU
{
    public class CPUInfoViewModel
    {
        public int ID { get; }
        public string Name { get; } = string.Empty;
        public string Manufacturer { get; } = string.Empty;
        public string Model { get; } = string.Empty;
        public string SocketName { get; } = string.Empty;
        public int CountCores { get; } = 0;
        public ScoreCoefficiented CountCoresScore { get; } = null!;
        public int CountThreads { get;} = 0;
        public ScoreCoefficiented CountThreadsScore { get; } = null!;
        public int BaseFrequency { get; } = 0;
        public ScoreCoefficiented BaseFrequencyScore { get; } = null!;
        public int RAMTypeID { get;  }
        public ScoreCoefficiented RAMTypeScore { get; } = null!;
        public Score TotalScore { get; } = null!;

        public CPUInfoViewModel()
        {
            CountCoresScore = new ScoreCoefficiented(new Score(), 1);
            CountThreadsScore = new ScoreCoefficiented(new Score(), 1);
            BaseFrequencyScore = new ScoreCoefficiented(new Score(), 1);
            RAMTypeScore = new ScoreCoefficiented(new Score(), 1);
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
            TotalScore = ReassessmentHelper.Help(CountCoresScore, CountThreadsScore, BaseFrequencyScore, RAMTypeScore);
        }
    }
}
