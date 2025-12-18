using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models.Auth;
using DiplomMagistrProject.Application.ViewModels.Auth;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.Auth
{
    public class RoleService : IRoleService
    {
        private readonly UpgradePCApplicationContext _context;

        public RoleService(UpgradePCApplicationContext context)
        {
            _context = context;
        }

        public async Task Add(RoleAddViewModel role)
        {
            var roleByName = await _context.Roles.FirstOrDefaultAsync(item => item.Name == role.Name);
            if (roleByName != null)
                throw new Exception($"Роль с именем {role.Name} уже существует");
            var newRole = new RoleEntity()
            {
                Name = role.Name,
                HasCreateItemRight = role.HasCreateItemRight,
                HasRemoveItemRight = role.HasRemoveItemRight,
                HasCreateUserRight = role.HasCreateUserRight,
                HasBanUserRight = role.HasBanUserRight,
                HasRemoveUserRight = role.HasRemoveUserRight,
                HasViewHiddenRight = role.HasViewHiddenRight
            };
            _context.Roles.Add(newRole);
            await _context.SaveChangesAsync();
            return;
        }

        public async Task<IEnumerable<RoleEntity>> GetAll()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<RoleEntity?> GetByID(int id)
        {
            return await _context.Roles.FirstOrDefaultAsync(r => r.ID == id);
        }

        public async Task Remove(RoleDeleteViewModel viewModel)
        {
            var roleByID = await _context.Roles.FirstOrDefaultAsync(item => item.ID == viewModel.SelectedRole.ID);
            if (roleByID == null)
                throw new Exception($"Роль не найдена. Роль не удалена");
            _context.Roles.Remove(roleByID);
            await _context.SaveChangesAsync();
        }

        public async Task Update(RoleUpdateViewModel viewModel)
        {
            var roleByID = await _context.Roles.FirstOrDefaultAsync(item => item.ID == viewModel.ID);
            if (roleByID == null)
                throw new Exception($"Роль не найдена. Изменения не удались");
            roleByID.Name = viewModel.Name;
            roleByID.HasCreateItemRight = viewModel.HasCreateItemRight;
            roleByID.HasRemoveItemRight = viewModel.HasRemoveItemRight;
            roleByID.HasCreateUserRight = viewModel.HasCreateUserRight;
            roleByID.HasRemoveUserRight = viewModel.HasRemoveUserRight;
            roleByID.HasBanUserRight = viewModel.HasBanUserRight;
            roleByID.HasViewHiddenRight = viewModel.HasViewHiddenRight;
            _context.Roles.Update(roleByID);
            await _context.SaveChangesAsync();
        }
    }
}
