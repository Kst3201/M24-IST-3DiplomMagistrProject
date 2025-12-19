namespace DiplomMagistrProject.Application.Services.VideoCard.GPU
{
    public interface IGPUService
    {
        Task<GPUDTO> Add(GPUDTO viewModel);

        Task<IEnumerable<GPUDTO>> GetAll();

        Task<IEnumerable<GPUDTO>> GetAllSearch(string search);

        Task<GPUDTO> GetByID(int id);

        Task Remove(int id);

        Task<GPUDTO> Update(GPUDTO viewModel);
    }
}
