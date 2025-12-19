using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Helpers
{
    public static class ReassessmentHelper
    {
        public static Score Help(params ScoreCoefficiented[] scores)
        {
            List<double> coefficients = GetCoefficient(scores.Select(item => item.Coefficient).ToList());
            double scoreOne = 0;
            double scoreTwo = 0;
            double scoreThree = 0;
            double scoreFour = 0;
            double scoreFive = 0;
            for (int i = 0; i < scores.Length; i++)
            {
                scoreOne += scores[i].ScoreOne * coefficients[i];
                scoreTwo += scores[i].ScoreTwo * coefficients[i];
                scoreThree += scores[i].ScoreThree * coefficients[i];
                scoreFour += scores[i].ScoreFour * coefficients[i];
                scoreFive += scores[i].ScoreFive * coefficients[i];
            }
            return new Score(scoreOne, scoreTwo, scoreThree, scoreFour, scoreFive);
        }

        private static List<double> GetCoefficient(List<double> coefficients)
        {
            double sum = 0;
            foreach (double coefficient in coefficients)
            {
                sum += coefficient;
            }
            List<double> result = new List<double>();
            if (sum == 0)
            {
                sum = 1;
            }
            foreach (var coefficient in coefficients)
            {
                result.Add(coefficient / sum);
            }
            return result;
        }



    }
}
