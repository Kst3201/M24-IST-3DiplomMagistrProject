using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.VideoCards;
using DiplomMagistrProject.Application.Services.VideoCard.GPU;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard.GPU;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Services.VideoCard
{
    public class VideoCardDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public int GPUID { get; }
        public Score GPUScore { get; }
        public string PCIEInterface { get; }
        public int CountPCIELines { get; }
        public int RecommendedBlockPower { get; }
        public int CountPinsAdditionalPower { get; }
        public int CapacityVideoMemory { get; }
        public Score CapacityVideoMemoryScore { get; }
        public int MaxThroughputCapacity { get; }
        public Score MaxThroughputCapacityScore { get; }
        public int MemoryFrequency { get; }
        public Score MemoryFrequencyScore { get; }
        public int CountMonitors { get; }
        public Score CountMonitorsScore { get; }
        public double Price { get; }
        public Score PriceScore { get; }

        public VideoCardDTO(VideoCardEntity vc)
        {
            ID = vc.ID;
            Name = vc.Name;
            Manufacturer = vc.Manufacturer;
            Model = vc.Model;
            GPUID = vc.GPUID;
            GPUInfoViewModel gpuInfo = new GPUInfoViewModel(new GPUDTO(vc.GPU));
            GPUScore = gpuInfo.TotalScore;
            PCIEInterface = vc.PCIEInterface.Name ?? string.Empty;
            CountPCIELines = vc.CountPCIELines;
            RecommendedBlockPower = vc.RecommendedBlockPower;
            CountPinsAdditionalPower = vc.CountPinsAdditionalPower;
            CapacityVideoMemory = vc.CapacityVideoMemory.Value;
            CapacityVideoMemoryScore = GetScore(vc.CapacityVideoMemory);
            MaxThroughputCapacity = vc.MaxThroughputCapacity.Value;
            MaxThroughputCapacityScore = GetScore(vc.MaxThroughputCapacity);
            MemoryFrequency = vc.MemoryFrequency.Value;
            MemoryFrequencyScore = GetScore(vc.MemoryFrequency);
            CountMonitors = vc.CountMonitors.Value;
            CountMonitorsScore = GetScore(vc.CountMonitors);
            Price = vc.Price.Value;
            PriceScore = GetScore(vc.Price);
        }

        public VideoCardDTO(int iD, string name, string manufacturer, string model, int gPUID, string pCIEInterface,
            int countPCIELines, int recommendedBlockPower, int countPinsAdditionalPower, int capacityVideoMemory, int maxThroughputCapacity,
            int memoryFrequency, int countMonitors, double price)
        {
            ID = iD;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            GPUID = gPUID;
            GPUScore = new Score();
            PCIEInterface = pCIEInterface;
            CountPCIELines = countPCIELines;
            RecommendedBlockPower = recommendedBlockPower;
            CountPinsAdditionalPower = countPinsAdditionalPower;
            CapacityVideoMemory = capacityVideoMemory;
            CapacityVideoMemoryScore = new Score();
            MaxThroughputCapacity = maxThroughputCapacity;
            MaxThroughputCapacityScore = new Score();
            MemoryFrequency = memoryFrequency;
            MemoryFrequencyScore = new Score();
            CountMonitors = countMonitors;
            CountMonitorsScore = new Score();
            Price = price;
            PriceScore = new Score();
        }

        private Score GetScore(ScoredEntity entity)
        {
            return new Score(entity.ScoreOne, entity.ScoreTwo, entity.ScoreThree, entity.ScoreFour, entity.ScoreFive);
        }
    }
}
