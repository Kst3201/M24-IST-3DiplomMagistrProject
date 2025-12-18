namespace DiplomMagistrProject.Application.Services.VideoCard.GPU
{
    public class GPUDTO
    {

        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public int BaseFrequency { get; }
        public int CountUniversalProcessors { get; }
        public int CountTexturerBlocks { get; }
        public int CountRasterizationBlocks { get; }
        public int CountRTCores { get; }
        public int CountTensorCores { get; }

        public GPUDTO(int id, string name, string manufacturer, string model, int baseFrequency, int countUniversalProcessors,
            int countTexturerBlocks, int countRasterizationBlocks, int countRTCores, int countTensorCores)
        {
            ID = id;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            BaseFrequency = baseFrequency;
            CountUniversalProcessors = countUniversalProcessors;
            CountTexturerBlocks = countTexturerBlocks;
            CountRasterizationBlocks = countRasterizationBlocks;
            CountRTCores = countRTCores;
            CountTensorCores = countTensorCores;
        }
    }
}
