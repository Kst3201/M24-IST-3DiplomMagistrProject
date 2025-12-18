using DiplomMagistrProject.Application.Models;

namespace DiplomMagistrProject.Application.Services.Fuzzy
{
    public interface IFuzzyService
    {
        int Max { get; }
        int Min { get; }

        ScoredEntity Fuzzify(int value);
        double Defazzify(ScoredEntity score);

        void SetMax(int value);
        void SetMin(int value);
        void SetMaxMin(int max, int min);
    }
}
