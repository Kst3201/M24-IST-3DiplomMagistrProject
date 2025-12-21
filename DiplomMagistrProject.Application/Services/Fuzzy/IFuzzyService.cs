using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Services.Fuzzy.FuzzifyFunctions;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Services.Fuzzy
{
    public enum CriterianDirection
    {
        Ascending,
        Descending
    }

    public interface IFuzzyService<T>
    {
        T Max { get; }
        T Min { get; }

        ScoredEntity Fuzzify(T value, CriterianDirection direction = CriterianDirection.Ascending);
        double Defazzify(Score score);

        void SetMax(T value);
        void SetMin(T value);
        void SetMaxMin(T max, T min);
    }
}
