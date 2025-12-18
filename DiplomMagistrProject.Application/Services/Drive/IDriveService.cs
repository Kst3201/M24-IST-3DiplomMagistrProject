using DiplomMagistrProject.Application.Models.Drives;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.Drive;

namespace DiplomMagistrProject.Application.Services.Drive
{
    public interface IDriveService
    {
        Task Add(DriveDTO viewModel);

        Task<IEnumerable<DriveEntity>> GetAll();

        Task<DriveEntity?> GetByID(int id);

        Task Remove(int id);

        Task Update(DriveDTO viewModel);
    }
}
