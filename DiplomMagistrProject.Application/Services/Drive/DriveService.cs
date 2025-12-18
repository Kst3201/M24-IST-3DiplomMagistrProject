using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.CPU;
using DiplomMagistrProject.Application.Models.Drives;
using DiplomMagistrProject.Application.Services.Fuzzy;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.CPU;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.Drive;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.Drive
{
    public class DriveService : IDriveService
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly DriveCapacityService _capacityService;
        private readonly DriveSpeedDataTransferService _sdtService;

        public DriveService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _capacityService = new DriveCapacityService(context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _sdtService = new DriveSpeedDataTransferService(context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
        }

        public async Task Add(DriveDTO viewModel)
        {
            var foundedItem = await _context.Drives
                .Include(item => item.Capacity)
                .Include(item => item.SpeedDataTransfer)
                .Include(item => item.ConnectorInterface)
                .FirstOrDefaultAsync(item => item.Name == viewModel.Name && item.Manufacturer == viewModel.Manufacturer && item.Model == viewModel.Model); ;
            if (foundedItem != null) throw new ArgumentException($"Накопитель с названием {viewModel.Name} уже существует");
            var connect = await GetOrAddByName(_context.DriveConnectionInterfaces, viewModel.ConnectionInterface);
            var capacity = await _capacityService.GetOrAdd(viewModel.Capacity);
            var speedData = await _sdtService.GetOrAdd(viewModel.SpeedData);
            DriveEntity newValue = new DriveEntity()
            {
                Name = viewModel.Name,
                Manufacturer = viewModel.Manufacturer,
                Model = viewModel.Model,
                CapacityID = capacity.ID,
                SpeedDataTransferID = speedData.ID,
                ConnectorInterfaceID = speedData.ID
            };
            await _context.Drives.AddAsync(newValue);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<DriveEntity>> GetAll()
        {
            return await _context.Drives
                .Include(item => item.Capacity)
                .Include(item => item.SpeedDataTransfer)
                .Include(item => item.ConnectorInterface)
                .ToListAsync();
        }

        public async Task<DriveEntity?> GetByID(int id)
        {
            return await _context.Drives
                .Include(item => item.Capacity)
                .Include(item => item.SpeedDataTransfer)
                .Include(item => item.ConnectorInterface)
                .FirstOrDefaultAsync(item => item.ID == id);
        }

        public async Task Remove(int id)
        {
            var founded = await _context.Drives.FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Не удалось удалить накопитель. Накопитель не найден");
            _context.Drives.Remove(founded);
            await _context.SaveChangesAsync();
        }

        public async Task Update(DriveDTO viewModel)
        {
            var founded = await _context.Drives.FirstOrDefaultAsync(item => item.ID == viewModel.ID);
            if (founded == null)
                throw new Exception($"Невозможно изменить накопитель. Накопитель не был найден");
            var capacity = await _capacityService.GetOrAdd(viewModel.Capacity);
            var speedData = await _sdtService.GetOrAdd(viewModel.SpeedData);
            var connector = await GetOrAddByName(_context.DriveConnectionInterfaces, viewModel.ConnectionInterface);
            founded.Name = viewModel.Name;
            founded.Manufacturer = viewModel.Manufacturer;
            founded.Model = viewModel.Model;
            founded.CapacityID = capacity.ID;
            founded.SpeedDataTransferID = speedData.ID;
            founded.ConnectorInterfaceID = connector.ID;
            _context.Drives.Update(founded);
            await _context.SaveChangesAsync();
        }
        private async Task<T> GetOrAddByName<T>(DbSet<T> db, string name, StringComparison comparison = StringComparison.CurrentCultureIgnoreCase) where T : class, IEntityWithName, new()
        {
            var value = await db.FirstOrDefaultAsync(item => item.Name.Equals(name, comparison));
            if (value != null) return value;
            T newValue = new T { Name = name };
            db.Add(newValue);
            return newValue;
        }
    }
}
