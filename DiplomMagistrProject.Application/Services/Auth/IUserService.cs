using DiplomMagistrProject.Application.Models.Auth;

namespace DiplomMagistrProject.Application.Services.Auth
{
    public interface IUserService
    {
        Task<UserEntity?> Login(string login, string password);
        Task<UserEntity?> GetByID(int id);
        Task<IEnumerable<RoleEntity>> GetRolesForRegist();
        Task<bool> Register(string login, string password, int roleID);
        Task<UserEntity?> ChangePassword(string login, string password, string newPassword);
        Task Remove(int id);
    }
}
