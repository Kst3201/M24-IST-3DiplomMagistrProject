using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Services.Fuzzy.FuzzifyFunctions;

namespace DiplomMagistrProject.Application.Services
{
    public interface IIntValueScoredService<T> where T : IntValueScoredEntity
    {
        Task<T> Add(int value);

        Task<T> GetOrAdd(int value);

        Task Reassessment(int value);

        Task<int?> GetMax();
        Task<int?> GetMin();
    }
}
