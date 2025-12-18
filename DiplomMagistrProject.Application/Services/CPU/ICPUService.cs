using DiplomMagistrProject.Application.Models.CPU;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.CPU;

namespace DiplomMagistrProject.Application.Services.CPU
{
    public interface ICPUService
    {
        Task Add(CPUDTO cpu);

        Task<IEnumerable<CPUEntity>> GetAll();

        Task<CPUEntity?> GetByID(int id);

        Task Remove(int id);

        Task Update(CPUDTO cpu);

    }
}
