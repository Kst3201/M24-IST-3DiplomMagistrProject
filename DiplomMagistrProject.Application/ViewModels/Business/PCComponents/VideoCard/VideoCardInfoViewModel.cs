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
        private const double PRICECOEFF = 0.5;

        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int GPUID { get; set; } = 0;
        public ScoreCoefficiented GPUScore { get; set; } = null!;
        public string PCIEInterface { get; set; } = string.Empty;
        public int CountPCIELines { get; set; } = 0;
        public int RecommendedBlockPower { get; set; } = 0;
        public int CountPinsAdditionalPower { get; set; } = 0;
        public int CapacityVideoMemory { get; set; } = 0;
        public ScoreCoefficiented CapacityVideoMemoryScore { get; set; } = null!;
        public int MaxThroughputCapacity { get; set; } = 0;
        public ScoreCoefficiented MaxThroughputCapacityScore { get; set; } = null!;
        public int MemoryFrequency { get; set; } = 0;
        public ScoreCoefficiented MemoryFrequencyScore { get; set; } = null!;
        public int CountMonitors { get; set; } = 0;
        public ScoreCoefficiented CountMonitorsScore { get; set; } = null!;
        public double Price { get; set; } = 0;
        public ScoreCoefficiented PriceScore { get; set; } = null!;
        public Score TotalScore { get; set; } = null!;

        public VideoCardInfoViewModel()
        {

        }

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
            Price = dto.Price;
            PriceScore = new ScoreCoefficiented(dto.PriceScore, PRICECOEFF);
            TotalScore = ReassessmentHelper.Help(GPUScore, CapacityVideoMemoryScore, MaxThroughputCapacityScore, MemoryFrequencyScore,
                CountMonitorsScore);
        }
    }
}
