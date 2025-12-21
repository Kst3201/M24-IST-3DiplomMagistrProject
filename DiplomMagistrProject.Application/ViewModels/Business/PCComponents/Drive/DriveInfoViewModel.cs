using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Drive
{
    public class DriveInfoViewModel
    {
        private const double CAPACITYSCORECOEFF = 0.8;
        private const double SPEEDDATATRANSFERCOEFF = 0.5;
        private const double PRICECOEFF = 0.5;

        public int ID { get; set; } = 0;
        public string Name { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Capacity { get; set;  } = 0;
        public ScoreCoefficiented CapacityScore { get; set; } = null!;
        public int SpeedData { get; set; } = 0;
        public ScoreCoefficiented SpeedDataScore { get; set; } = null!;
        public string ConnectionInterface { get; set; } = string.Empty;
        public double Price { get; set; } = 0;
        public ScoreCoefficiented PriceScore { get; set; } = null!;
        public Score TotalScore { get; set; } = null!;

        public DriveInfoViewModel()
        {

        }

        public DriveInfoViewModel(DriveDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            Manufacturer = dto.Manufacturer;
            Model = dto.Model;
            Capacity = dto.Capacity;
            CapacityScore = new ScoreCoefficiented(dto.CapacityScore, CAPACITYSCORECOEFF);
            SpeedData = dto.SpeedData;
            SpeedDataScore = new ScoreCoefficiented(dto.SpeedDataScore, SPEEDDATATRANSFERCOEFF);
            ConnectionInterface = dto.ConnectionInterface;
            Price = dto.Price;
            PriceScore = new ScoreCoefficiented(dto.PriceScore, PRICECOEFF);
            TotalScore = ReassessmentHelper.Help(CapacityScore, SpeedDataScore);
        }
    }
}
