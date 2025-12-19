using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.VideoCard;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard
{
    public class VideoCardInfoViewModel
    {
        private const double GPUCOEFF = 0.95;
        private const double CAPACITYVIDEOMEMORYCOEFF = 0.85;
        private const double MAXTHROUGHPUTCAPACITYCOEFF = 0.8;
        private const double MEMORYFREQUENCYCOEFF = 0.7;
        private const double COUNTMONITORSCOEFF = 0.3;

        public int ID { get; }
        public string Name { get; } = string.Empty;
        public string Manufacturer { get; } = string.Empty;
        public string Model { get; } = string.Empty;
        public int GPUID { get; } = 0;
        public ScoreCoefficiented GPUScore { get; }
        public string PCIEInterface { get; } = string.Empty;
        public int CountPCIELines { get; } = 0;
        public int RecommendedBlockPower { get; } = 0;
        public int CountPinsAdditionalPower { get; } = 0;
        public int CapacityVideoMemory { get; } = 0;
        public ScoreCoefficiented CapacityVideoMemoryScore { get; }
        public int MaxThroughputCapacity { get; } = 0;
        public ScoreCoefficiented MaxThroughputCapacityScore { get; }
        public int MemoryFrequency { get; } = 0;
        public ScoreCoefficiented MemoryFrequencyScore { get; }
        public int CountMonitors { get; } = 0;
        public ScoreCoefficiented CountMonitorsScore { get; }
        public Score TotalScore { get; }

        public VideoCardInfoViewModel(VideoCardDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            GPUID = dto.GPUID;
            GPUScore = new ScoreCoefficiented(dto.GPUScore, GPUCOEFF);
            PCIEInterface = dto.PCIEInterface;
            CountPCIELines = dto.CountPCIELines;
            RecommendedBlockPower = dto.RecommendedBlockPower;
            CountPinsAdditionalPower = dto.CountPinsAdditionalPower;
            CapacityVideoMemory = dto.CapacityVideoMemory;
            CapacityVideoMemoryScore = new ScoreCoefficiented(dto.CapacityVideoMemoryScore, CAPACITYVIDEOMEMORYCOEFF);
            MaxThroughputCapacity = dto.MaxThroughputCapacity;
            MaxThroughputCapacityScore = new ScoreCoefficiented(dto.MaxThroughputCapacityScore, MAXTHROUGHPUTCAPACITYCOEFF);
            MemoryFrequency = dto.MemoryFrequency;
            MemoryFrequencyScore = new ScoreCoefficiented(dto.MemoryFrequencyScore, MEMORYFREQUENCYCOEFF);
            CountMonitors = dto.CountMonitors;
            CountMonitorsScore = new ScoreCoefficiented(dto.CountMonitorsScore, COUNTMONITORSCOEFF);
            TotalScore = ReassessmentHelper.Help(GPUScore, CapacityVideoMemoryScore, MaxThroughputCapacityScore, MemoryFrequencyScore, CountMonitorsScore);
        }
    }
}
