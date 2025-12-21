using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.Drives;
using DiplomMagistrProject.Application.Services.CPU;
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
        private readonly DrivePriceService _priceService;

        public DriveService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _capacityService = new DriveCapacityService(context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _sdtService = new DriveSpeedDataTransferService(context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _priceService = new DrivePriceService(context, creator.CreateDouble(FuzzyServiceCreator.FuzzyServiceType.Native));
        }

        public async Task<DriveDTO> Add(DriveDTO dto)
        {
            try
            {
                var foundedItem = await _context.Drives
                    .Include(item => item.Capacity)
                    .Include(item => item.SpeedDataTransfer)
                    .Include(item => item.ConnectorInterface)
                    .Include(item => item.Price)
                    .FirstOrDefaultAsync(item => item.Name == dto.Name && item.Manufacturer == dto.Manufacturer && item.Model == dto.Model); ;
                if (foundedItem != null) throw new ArgumentException($"Накопитель с названием {dto.Name} уже существует");
                var connect = await GetOrAddByName(_context, _context.DriveConnectionInterfaces, dto.ConnectionInterface);
                var capacity = await _capacityService.GetOrAdd(dto.Capacity);
                var speedData = await _sdtService.GetOrAdd(dto.SpeedData);
                var price = await _priceService.GetOrAdd(dto.Price);
                DriveEntity newValue = new DriveEntity()
                {
                    Name = dto.Name,
                    Manufacturer = dto.Manufacturer,
                    Model = dto.Model,
                    CapacityID = capacity.ID,
                    SpeedDataTransferID = speedData.ID,
                    PriceID = price.ID,
                    ConnectorInterfaceID = connect.ID
                };
                await _context.Drives.AddAsync(newValue);
                await _context.SaveChangesAsync();
                return await GetByID(newValue.ID);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw ex;
            }
        }

        public async Task<IEnumerable<DriveDTO>> GetAll()
        {
            var list = await _context.Drives
                .Include(item => item.Capacity)
                .Include(item => item.SpeedDataTransfer)
                .Include(item => item.ConnectorInterface)
                .Include(item => item.Price)
                .ToListAsync();
            List<DriveDTO> result = new List<DriveDTO>();
            foreach (var item in list)
            {
                result.Add(new DriveDTO(item));
            }
            return result;
        }

        public async Task<List<DriveDTO>> GetAllAsync(string searchTerm)
        {
            try
            {
                var query = _context.Drives
                .Include(item => item.Capacity)
                .Include(item => item.SpeedDataTransfer)
                .Include(item => item.ConnectorInterface)
                .Include(item => item.Price)
                .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(c => c.Name.ToLower().Contains(searchTerm));
                }

                query = query.OrderBy(c => c.Name);
                var cpus = await query.ToListAsync();
                return cpus.Select(item => new DriveDTO(item)).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<DriveDTO> GetByID(int id)
        {
            var founded = await _context.Drives
                .Include(item => item.Capacity)
                .Include(item => item.SpeedDataTransfer)
                .Include(item => item.ConnectorInterface)
                .Include(item => item.Price)
                .FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Накопитель не найден");
            return new DriveDTO(founded);
        }

        public async Task Remove(int id)
        {
            var founded = await _context.Drives.FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Не удалось удалить накопитель. Накопитель не найден");
            _context.Drives.Remove(founded);
            await _context.SaveChangesAsync();
        }

        public async Task<DriveDTO> Update(DriveDTO dto)
        {
            var founded = await _context.Drives.FirstOrDefaultAsync(item => item.ID == dto.ID);
            if (founded == null)
                throw new Exception($"Невозможно изменить накопитель. Накопитель не был найден");
            var capacity = await _capacityService.GetOrAdd(dto.Capacity);
            var speedData = await _sdtService.GetOrAdd(dto.SpeedData);
            var connector = await GetOrAddByName(_context, _context.DriveConnectionInterfaces, dto.ConnectionInterface);
            var price = await _priceService.GetOrAdd(dto.Price);
            founded.Name = dto.Name;
            founded.Manufacturer = dto.Manufacturer;
            founded.Model = dto.Model;
            founded.CapacityID = capacity.ID;
            founded.SpeedDataTransferID = speedData.ID;
            founded.PriceID = price.ID;
            founded.ConnectorInterfaceID = connector.ID;
            _context.Drives.Update(founded);
            await _context.SaveChangesAsync();
            return await GetByID(founded.ID);
        }
        private async Task<T> GetOrAddByName<T>(DbContext context, DbSet<T> db, string name) where T : class, IEntityWithName, new()
        {
            var value = await db.FirstOrDefaultAsync(item => item.Name.ToLower() == name.ToLower());
            if (value != null) return value;
            T newValue = new T { Name = name };
            db.Add(newValue);
            return newValue;
        }
    }
}
