using DiplomMagistrProject.Application.Models.Drives;
using DiplomMagistrProject.Application.Models.Motherboard;
using DiplomMagistrProject.Application.Services.Drive;

namespace DiplomMagistrProject.Application.Services.Motherboard
{
    public interface IMotherboardService
    {
        Task Add(MotherboardDTO viewModel);

        Task<IEnumerable<MotherboardEntity>> GetAll();

        Task<MotherboardEntity?> GetByID(int id);

        Task Remove(int id);

        Task Update(MotherboardDTO viewModel);
    }
}
