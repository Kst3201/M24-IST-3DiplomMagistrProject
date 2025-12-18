using DiplomMagistrProject.Application.Models.RAMs;
using DiplomMagistrProject.Application.Models.VideoCards.GPUs;
using DiplomMagistrProject.Application.Services.RAM;

namespace DiplomMagistrProject.Application.Services.VideoCard.GPU
{
    public interface IGPUService
    {
        Task Add(GPUDTO viewModel);

        Task<IEnumerable<GPUEntity>> GetAll();

        Task<GPUEntity?> GetByID(int id);

        Task Remove(int id);

        Task Update(GPUDTO viewModel);
    }
}
