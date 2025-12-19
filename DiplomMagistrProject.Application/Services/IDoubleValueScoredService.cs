using DiplomMagistrProject.Application.Models;

namespace DiplomMagistrProject.Application.Services
{
    public interface IDoubleValueScoredService<T> where T : DoubleValueScoredEntity
    {
        Task<T> Add(double value);

        Task<T> GetOrAdd(double value);

        Task Reassessment(double max, double min);

        Task<double?> GetMax();
        Task<double?> GetMin();
    }
}
