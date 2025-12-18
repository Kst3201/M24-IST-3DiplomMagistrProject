using DiplomMagistrProject.Application.Models.Auth;
using DiplomMagistrProject.Application.ViewModels.Auth;

namespace DiplomMagistrProject.Application.Services.Auth
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleEntity>> GetAll();

        Task<RoleEntity?> GetByID(int id);

        Task Add(RoleAddViewModel role);

        Task Remove(RoleDeleteViewModel role);

        Task Update(RoleUpdateViewModel role);
    }
}
