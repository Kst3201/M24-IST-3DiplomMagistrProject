using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DiplomMagistrProject.Application.ViewModels.Business.Scores
{
    public class Score
    {

        [Required]
        public double ScoreOne { get; set; }
        [Required]
        public double ScoreTwo { get; set; }
        [Required]
        public double ScoreThree { get; set; }
        [Required]
        public double ScoreFour { get; set; }
        [Required]
        public double ScoreFive { get; set; }

        public Score()
        {
            ScoreOne = 0;
            ScoreTwo = 0;
            ScoreThree = 0;
            ScoreFour = 0;
            ScoreFive = 0;
        }
        [JsonConstructor]
        public Score(double scoreOne, double scoreTwo, double scoreThree, double scoreFour, double scoreFive)
        {
            ScoreOne = scoreOne;
            ScoreTwo = scoreTwo;
            ScoreThree = scoreThree;
            ScoreFour = scoreFour;
            ScoreFive = scoreFive;
        }

    }
}
