using DiplomMagistrProject.Application.Services.CPU;

namespace DiplomMagistrProject.Application.Services.Drive
{
    public interface IDriveService 
    {
        Task<DriveDTO> Add(DriveDTO viewModel);

        Task<IEnumerable<DriveDTO>> GetAll();
        Task<List<DriveDTO>> GetAllAsync(string searchTerm);

        Task<DriveDTO> GetByID(int id);

        Task Remove(int id);

        Task<DriveDTO> Update(DriveDTO viewModel);
    }
}
