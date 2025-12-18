namespace DiplomMagistrProject.Application.Services.VideoCard
{
    public class VideoCardDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public int GPUID { get; }
        public string PCIEInterface { get; }
        public int CountPCIELines { get; }
        public int RecommendedBlockPower { get; }
        public int CountPinsAdditionalPower { get; }
        public int CapacityVideoMemory { get; }
        public int MaxThroughputCapacity { get; }
        public int MemoryFrequency { get; }
        public int CountMonitors { get; }

        public VideoCardDTO(int iD, string name, string manufacturer, string model, int gPUID, string pCIEInterface,
            int countPCIELines, int recommendedBlockPower, int countPinsAdditionalPower, int capacityVideoMemory, int maxThroughputCapacity,
            int memoryFrequency, int countMonitors)
        {
            ID = iD;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            GPUID = gPUID;
            PCIEInterface = pCIEInterface;
            CountPCIELines = countPCIELines;
            RecommendedBlockPower = recommendedBlockPower;
            CountPinsAdditionalPower = countPinsAdditionalPower;
            CapacityVideoMemory = capacityVideoMemory;
            MaxThroughputCapacity = maxThroughputCapacity;
            MemoryFrequency = memoryFrequency;
            CountMonitors = countMonitors;
        }
    }
}
