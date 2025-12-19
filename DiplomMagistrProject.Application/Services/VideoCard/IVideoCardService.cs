namespace DiplomMagistrProject.Application.Services.VideoCard
{
    public interface IVideoCardService
    {
        Task<VideoCardDTO> Add(VideoCardDTO viewModel);

        Task<IEnumerable<VideoCardDTO>> GetAll();

        Task<IEnumerable<VideoCardDTO>> GetAllSearch(string searchTerm);

        Task<VideoCardDTO> GetByID(int id);

        Task Remove(int id);

        Task<VideoCardDTO> Update(VideoCardDTO viewModel);
    }
}
