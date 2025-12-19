using DiplomMagistrProject.Application.Models;

namespace DiplomMagistrProject.Application.Services.Fuzzy
{
    public interface IFuzzyService<T>
    {
        T Max { get; }
        T Min { get; }

        ScoredEntity Fuzzify(T value);
        double Defazzify(ScoredEntity score);

        void SetMax(T value);
        void SetMin(T value);
        void SetMaxMin(T max, T min);
    }
}
