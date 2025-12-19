using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.Drives;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Services.Drive
{
    public class DriveDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public int Capacity { get; }
        public Score CapacityScore { get; }
        public int SpeedData { get; }
        public Score SpeedDataScore { get; }
        public double Price { get; }
        public Score PriceScore { get; }
        public string ConnectionInterface { get; }

        public DriveDTO(DriveEntity drive)
        {
            ID = drive.ID;
            Name = drive.Name;
            Manufacturer = drive.Manufacturer;
            Model = drive.Model;
            Capacity = drive.Capacity.Value;
            CapacityScore = GetScore(drive.Capacity);
            SpeedData = drive.SpeedDataTransfer.Value;
            SpeedDataScore = GetScore(drive.SpeedDataTransfer);
            Price = drive.Price.Value;
            PriceScore = GetScore(drive.Price);
            ConnectionInterface = drive.ConnectorInterface.Name;

        }

        public DriveDTO(int id, string name, string manufacturer, string model, int capacity, int speedData, double price, string connectionInterface)
        {
            ID = id;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            Capacity = capacity;
            CapacityScore = new Score();
            SpeedData = speedData;
            SpeedDataScore = new Score();
            Price = price;
            PriceScore = new Score();
            ConnectionInterface = connectionInterface;
        }

        private Score GetScore(ScoredEntity entity)
        {
            return new Score(entity.ScoreOne, entity.ScoreTwo, entity.ScoreThree, entity.ScoreFour, entity.ScoreFive);
        }
    }
}
