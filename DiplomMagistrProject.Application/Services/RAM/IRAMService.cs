namespace DiplomMagistrProject.Application.Services.RAM
{
    public interface IRAMService
    {
        Task<RAMDTO> Add(RAMDTO viewModel);

        Task<IEnumerable<RAMDTO>> GetAll();

        Task<IEnumerable<RAMDTO>> GetAllSearch(string searchTerm);

        Task<RAMDTO> GetByID(int id);

        Task Remove(int id);

        Task<RAMDTO> Update(RAMDTO viewModel);
    }
}
