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

        public int ID { get; } = 0;
        public string Name { get; } = string.Empty;
        public string Manufacturer { get; } = string.Empty;
        public string Model { get; } = string.Empty;
        public int Capacity { get;  } = 0;
        public ScoreCoefficiented CapacityScore { get; }
        public int SpeedData { get; set; } = 0;
        public ScoreCoefficiented SpeedDataScore { get; set; }
        public string ConnectionInterface { get; set; } = string.Empty;
        public Score TotalScore { get; }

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
            TotalScore = ReassessmentHelper.Help(CapacityScore, SpeedDataScore);
        }
    }
}
