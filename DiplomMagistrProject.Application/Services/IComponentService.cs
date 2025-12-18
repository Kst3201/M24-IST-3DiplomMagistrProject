using DiplomMagistrProject.Application.Models.CPU;

namespace DiplomMagistrProject.Application.Services
{
    public interface IComponentService<T, TViewModel>
    {
        Task<IEnumerable<T>> GetAll();
        Task<T?> GetByID(int id);
        Task Add(TViewModel cpu);
        Task Remove(T cpu);
        Task Update(T cpu);
    }
}
