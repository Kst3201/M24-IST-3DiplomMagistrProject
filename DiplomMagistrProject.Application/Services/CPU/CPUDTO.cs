using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Services.CPU
{
    public class CPUDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public string SocketName { get; }
        public int CountCores { get; }
        public Score CountCoresScore { get; }
        public int CountThreads { get; }
        public Score CountThreadsScore { get; }
        public int BaseFrequency { get; }
        public Score BaseFrequencyScore { get; }
        public double Price { get; }
        public Score PriceScore { get; }
        public int RAMTypeID { get; }
        public Score RAMTypeScore { get; }  

        public CPUDTO(CPUEntity cpu)
        {
            ID = cpu.ID;
            Name = cpu.Name;
            Manufacturer = cpu.Manufacturer;
            Model = cpu.Model;
            SocketName = cpu.Socket.Name;
            CountCores = cpu.CountCores.Value;
            CountCoresScore = GetScore(cpu.CountCores);
            CountThreads = cpu.CountThreads.Value;
            CountThreadsScore = GetScore(cpu.CountThreads);
            BaseFrequency = cpu.BaseFrequency.Value;
            BaseFrequencyScore = GetScore(cpu.BaseFrequency);
            Price = cpu.Price.Value;
            PriceScore = GetScore(cpu.Price);
            RAMTypeID = cpu.RAMTypeID;
            RAMTypeScore = GetScore(cpu.RAMType);

        }

        public CPUDTO(int iD, string name, string manufacturer, string model, string socketName, int countCores, int countThreads, int baseFrequency, double price, int ramTypeID)
        {
            ID = iD;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            SocketName = socketName;
            CountCores = countCores;
            CountCoresScore = new Score(0, 0, 0, 0, 0);
            CountThreads = countThreads;
            CountThreadsScore = new Score(0, 0, 0, 0, 0);
            BaseFrequency = baseFrequency;
            BaseFrequencyScore = new Score(0, 0, 0, 0, 0);
            Price = price;
            PriceScore = new Score();
            RAMTypeID = ramTypeID;
            RAMTypeScore = new Score(0, 0, 0, 0, 0);
        }

        private Score GetScore(ScoredEntity entity)
        {
            return new Score(entity.ScoreOne, entity.ScoreTwo, entity.ScoreThree, entity.ScoreFour, entity.ScoreFive);
        }
    }
}
