using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.RAM
{
    public class RAMTypeAddViewModel
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public double ScoreOne { get; set; } = 0;
        [Required]
        public double ScoreTwo { get; set; } = 0;
        [Required]
        public double ScoreThree { get; set; } = 0;
        [Required]
        public double ScoreFour { get; set; } = 0;
        [Required]
        public double ScoreFive { get; set; } = 0;
    }
}
