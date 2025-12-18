using DiplomMagistrProject.Application.Models;

namespace DiplomMagistrProject.Application.Services.Fuzzy.DefuzzifyFunctions
{
    public interface IDefuzzifyFunction
    {
        double Defuzzify(ScoredEntity score);
    }
}
