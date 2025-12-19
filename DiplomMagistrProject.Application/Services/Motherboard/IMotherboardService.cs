namespace DiplomMagistrProject.Application.Services.Motherboard
{
    public interface IMotherboardService
    {
        Task<MotherboardDTO> Add(MotherboardDTO viewModel);

        Task<IEnumerable<MotherboardDTO>> GetAll();

        Task<IEnumerable<MotherboardDTO>> GetAllSearch(string searchTerm);

        Task<MotherboardDTO> GetByID(int id);

        Task Remove(int id);

        Task<MotherboardDTO> Update(MotherboardDTO viewModel);
    }
}
