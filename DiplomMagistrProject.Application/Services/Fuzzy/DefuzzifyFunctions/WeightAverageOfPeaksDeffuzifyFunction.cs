using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Services.Fuzzy.DefuzzifyFunctions
{
    public class WeightAverageOfPeaksDeffuzifyFunction : IDefuzzifyFunction
    {
        public double Defuzzify(Score score)
        {
            double result = 0;
            double divider = 0;
            result += 1 * score.ScoreOne;
            result += 2 * score.ScoreTwo;
            result += 3 * score.ScoreThree;
            result += 4 * score.ScoreFour;
            result += 5 * score.ScoreFive;
            divider += score.ScoreOne;
            divider += score.ScoreTwo;
            divider += score.ScoreThree;
            divider += score.ScoreFour;
            divider += score.ScoreFive;
            return Math.Round((double)result / divider, 3);
        }
    }
}
