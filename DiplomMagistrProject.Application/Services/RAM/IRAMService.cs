using DiplomMagistrProject.Application.Models.Drives;
using DiplomMagistrProject.Application.Models.RAMs;
using DiplomMagistrProject.Application.Services.Drive;

namespace DiplomMagistrProject.Application.Services.RAM
{
    public interface IRAMService
    {
        Task Add(RAMDTO viewModel);

        Task<IEnumerable<RAMEntity>> GetAll();

        Task<RAMEntity?> GetByID(int id);

        Task Remove(int id);

        Task Update(RAMDTO viewModel);
    }
}
