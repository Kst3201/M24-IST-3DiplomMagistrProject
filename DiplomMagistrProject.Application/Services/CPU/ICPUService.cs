
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU;

namespace DiplomMagistrProject.Application.Services.CPU
{
    public interface ICPUService
    {
        Task<CPUDTO> Add(CPUDTO cpu);

        Task<IEnumerable<CPUDTO>> GetAll();
        Task<List<CPUDTO>> GetAllAsync(string searchTerm);

        Task<CPUDTO> GetByID(int id);

        Task Remove(int id);

        Task<CPUDTO> Update(CPUDTO cpu);

    }
}
