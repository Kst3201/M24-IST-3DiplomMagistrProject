using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.Auth
{
    public class UserService : IUserService
    {
        private readonly UpgradePCApplicationContext _context;

        public UserService(UpgradePCApplicationContext context)
        {
            _context = context;
        }

        public async Task<UserEntity?> ChangePassword(string login, string password, string newPassword)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Login.Equals(login) && u.Password.Equals(password));
            if (user == null)
                return null;
            user.Password = newPassword;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<UserEntity?> GetByID(int id)
        {
            return await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.ID == id);
        }

        public async Task<IEnumerable<RoleEntity>> GetRolesForRegist()
        {
            return await _context.Roles.ToListAsync();

        }

        public async Task<UserEntity?> Login(string login, string password)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Login.Equals(login) && u.Password.Equals(password));
            if (user != null)
                await SetDateLogin(user);
            return user;
        }

        public async Task<bool> Register(string login, string password, int roleID)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Login.Equals(login));
            if (user != null)
                return false;
            UserEntity newUser = new UserEntity()
            {
                Login = login,
                Password = password,
                RoleID = roleID,
                DateRegist = DateTime.UtcNow
            };
            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task Remove(int id)
        {
            var user = await GetByID(id);
            if (user == null)
                return;
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        private async Task SetDateLogin(UserEntity user)
        {
            user.DateLastVisit = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
