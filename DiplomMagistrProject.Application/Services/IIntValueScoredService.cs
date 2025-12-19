using DiplomMagistrProject.Application.Models;

namespace DiplomMagistrProject.Application.Services
{
    public interface IIntValueScoredService<T> where T : IntValueScoredEntity
    {
        Task<T> Add(int value);

        Task<T> GetOrAdd(int value);

        Task Reassessment(int max, int min);

        Task<int?> GetMax();
        Task<int?> GetMin();
    }
}
