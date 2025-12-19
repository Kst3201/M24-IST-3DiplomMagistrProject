using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.Scores
{
    public class Score
    {

        [Required]
        public double ScoreOne { get; }
        [Required]
        public double ScoreTwo { get; }
        [Required]
        public double ScoreThree { get; }
        [Required]
        public double ScoreFour { get; }
        [Required]
        public double ScoreFive { get; }

        public Score()
        {
            ScoreOne = 0;
            ScoreTwo = 0;
            ScoreThree = 0;
            ScoreFour = 0;
            ScoreFive = 0;
        }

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
