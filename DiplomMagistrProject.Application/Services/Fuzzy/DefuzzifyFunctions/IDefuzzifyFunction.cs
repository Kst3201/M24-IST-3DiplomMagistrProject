using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;

namespace DiplomMagistrProject.Application.Services.Fuzzy.DefuzzifyFunctions
{
    public interface IDefuzzifyFunction
    {
        double Defuzzify(Score score);
    }
}
