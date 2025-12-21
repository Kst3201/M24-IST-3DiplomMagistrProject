using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.VideoCard.GPU;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard.GPU
{
    public class GPUInfoViewModel
    {
        private const double BASEFREQUENCYCOEFF = 0.65;
        private const double COUNTUNIVERSALPROCESSORSCOEFF = 0.95;
        private const double COUNTTEXTURERBLOCKSCOEFF = 0.7;
        private const double COUNTRASTERIZATIONCOEFF = 0.75;
        private const double COUNTRTCORESCOEFF = 0.55;
        private const double COUNTTENSORCORESCOEFF = 0.45;

        public int ID { get; }
        public string Name { get; } = string.Empty;
        public string Manufacturer { get; } = string.Empty;
        public string Model { get; } = string.Empty;
        public int BaseFrequency { get; }
        public ScoreCoefficiented BaseFrequencyScore { get; } = null!;
        public int CountUniversalProcessors { get; }
        public ScoreCoefficiented CountUniversalProcessorsScore { get; } = null!;
        public int CountTexturerBlocks { get; }
        public ScoreCoefficiented CountTexturerBlocksScore { get; } = null!;
        public int CountRasterizationBlocks { get; }
        public ScoreCoefficiented CountRasterizationBlocksScore { get; } = null!;
        public int CountRTCores { get; }
        public ScoreCoefficiented CountRTCoresScore { get; } = null!;
        public int CountTensorCores { get; }
        public ScoreCoefficiented CountTensorCoresScore { get; } = null!;
        public Score TotalScore { get; } = null!;

        public GPUInfoViewModel()
        {

        }

        public GPUInfoViewModel(GPUDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            BaseFrequency = dto.BaseFrequency;
            BaseFrequencyScore = new ScoreCoefficiented(dto.BaseFrequencyScore, BASEFREQUENCYCOEFF);
            CountUniversalProcessors = dto.CountUniversalProcessors;
            CountUniversalProcessorsScore = new ScoreCoefficiented(dto.CountUniversalProcessorsScore, COUNTUNIVERSALPROCESSORSCOEFF);
            CountTexturerBlocks = dto.CountTexturerBlocks;
            CountTexturerBlocksScore = new ScoreCoefficiented(dto.CountTexturerBlocksScore, COUNTTEXTURERBLOCKSCOEFF);
            CountRasterizationBlocks = dto.CountRasterizationBlocks;
            CountRasterizationBlocksScore = new ScoreCoefficiented(dto.CountRasterizationBlocksScore, COUNTRASTERIZATIONCOEFF);
            CountRTCores = dto.CountRTCores;
            CountRTCoresScore = new ScoreCoefficiented(dto.CountRTCoresScore, COUNTRTCORESCOEFF);
            CountTensorCores = dto.CountTensorCores;
            CountTensorCoresScore = new ScoreCoefficiented(dto.CountTensorCoresScore, COUNTTENSORCORESCOEFF);
            TotalScore = ReassessmentHelper.Help(BaseFrequencyScore, CountUniversalProcessorsScore, CountTexturerBlocksScore, CountRasterizationBlocksScore,
                CountRTCoresScore, CountTensorCoresScore);
        }
    }
}
