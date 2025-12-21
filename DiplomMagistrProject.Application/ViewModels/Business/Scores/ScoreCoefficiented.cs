using System.Text.Json.Serialization;

namespace DiplomMagistrProject.Application.ViewModels.Business.Scores
{
    public class ScoreCoefficiented : Score
    {

        public double Coefficient { get; set; }

        public ScoreCoefficiented(Score score, double coefficient) : 
            base(score.ScoreOne, score.ScoreTwo, score.ScoreThree, score.ScoreFour, score.ScoreFive)
        {
            Coefficient = coefficient;
        }

        public ScoreCoefficiented(int scoreOne, int scoreTwo, int scoreThree, int scoreFour, int scoreFive, double coefficient) : 
            base(scoreOne, scoreTwo, scoreThree, scoreFour, scoreFive)
        {
            Coefficient = coefficient;
        }

        public ScoreCoefficiented()
        {
        }

        [JsonConstructor]
        public ScoreCoefficiented(double scoreOne, double scoreTwo, double scoreThree, double scoreFour, double scoreFive, double coefficient) : base(scoreOne, scoreTwo, scoreThree, scoreFour, scoreFive)
        {
            Coefficient = coefficient;
        }
    }
}
