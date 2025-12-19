using DiplomMagistrProject.Application.Models;

namespace DiplomMagistrProject.Application.Services.Fuzzy.FuzzifyFunctions
{
    public interface IFuzzyFunction
    {
        double Fuzzify(int value);
        double FuzzifyDouble(double value);

    }
}
