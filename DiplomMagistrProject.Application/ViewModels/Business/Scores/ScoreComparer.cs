using DiplomMagistrProject.Application.Services.Fuzzy.DefuzzifyFunctions;

namespace DiplomMagistrProject.Application.ViewModels.Business.Scores
{
    public class ScoreComparer : IComparer<Score>
    {
        private readonly IDefuzzifyFunction _function;

        public ScoreComparer(IDefuzzifyFunction function)
        {
            _function = function;
        }

        public int Compare(Score? x, Score? y)
        {
            if (x == null && y == null) return 0;
            if (x == null && y != null) return -1;
            if (x != null && y == null) return 1;
            double xAssess = Math.Round(_function.Defuzzify(x ?? new Score()), 4);
            double yAssess = Math.Round(_function.Defuzzify(y ?? new Score()), 4);
            double sub = xAssess - yAssess;
            if (sub < 0) return 1;
            if (sub > 0) return -1;
            return 0;
        }
    }
}
