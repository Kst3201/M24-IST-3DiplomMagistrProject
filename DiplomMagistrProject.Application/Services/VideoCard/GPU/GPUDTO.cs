using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.VideoCards.GPUs;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Services.VideoCard.GPU
{
    public class GPUDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public int BaseFrequency { get; }
        public Score BaseFrequencyScore { get; }
        public int CountUniversalProcessors { get; }
        public Score CountUniversalProcessorsScore { get; }
        public int CountTexturerBlocks { get; }
        public Score CountTexturerBlocksScore { get; }
        public int CountRasterizationBlocks { get; }
        public Score CountRasterizationBlocksScore { get; }
        public int CountRTCores { get; }
        public Score CountRTCoresScore { get; }
        public int CountTensorCores { get; }
        public Score CountTensorCoresScore { get; }

        public GPUDTO(GPUEntity gpu)
        {
            ID = gpu.ID;
            Name = gpu.Name;
            Manufacturer = gpu.Manufacturer;
            Model = gpu.Model;
            BaseFrequency = gpu.BaseFrequency.Value;
            BaseFrequencyScore = GetScore(gpu.BaseFrequency);
            CountUniversalProcessors = gpu.CountUniversalProcessors.Value;
            CountUniversalProcessorsScore = GetScore(gpu.CountUniversalProcessors);
            CountTexturerBlocks = gpu.CountTexturerBlocks.Value;
            CountTexturerBlocksScore = GetScore(gpu.CountTexturerBlocks);
            CountRasterizationBlocks = gpu.CountRasterizationBlocks.Value;
            CountRasterizationBlocksScore = GetScore(gpu.CountRasterizationBlocks);
            CountRTCores = gpu.CountRTCores.Value;
            CountRTCoresScore = GetScore(gpu.CountRTCores);
            CountTensorCores = gpu.CountTensorCores.Value;
            CountTensorCoresScore = GetScore(gpu.CountTensorCores);
        }

        public GPUDTO(int id, string name, string manufacturer, string model, int baseFrequency, int countUniversalProcessors,
            int countTexturerBlocks, int countRasterizationBlocks, int countRTCores, int countTensorCores)
        {
            ID = id;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            BaseFrequency = baseFrequency;
            BaseFrequencyScore = new Score();
            CountUniversalProcessors = countUniversalProcessors;
            CountUniversalProcessorsScore = new Score();
            CountTexturerBlocks = countTexturerBlocks;
            CountTexturerBlocksScore = new Score();
            CountRasterizationBlocks = countRasterizationBlocks;
            CountRasterizationBlocksScore = new Score();
            CountRTCores = countRTCores;
            CountRTCoresScore = new Score();
            CountTensorCores = countTensorCores;
            CountTensorCoresScore = new Score();
        }

        private Score GetScore(ScoredEntity entity)
        {
            return new Score(entity.ScoreOne, entity.ScoreTwo, entity.ScoreThree, entity.ScoreFour, entity.ScoreFive);
        }
    }
}
