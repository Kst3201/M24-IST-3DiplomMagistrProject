using DiplomMagistrProject.Application.Models.RAMs;
using DiplomMagistrProject.Application.Models.VideoCards;
using DiplomMagistrProject.Application.Services.RAM;

namespace DiplomMagistrProject.Application.Services.VideoCard
{
    public interface IVideoCardService
    {
        Task Add(VideoCardDTO viewModel);

        Task<IEnumerable<VideoCardEntity>> GetAll();

        Task<VideoCardEntity?> GetByID(int id);

        Task Remove(int id);

        Task Update(VideoCardDTO viewModel);
    }
}
