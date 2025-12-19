using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.RAMs;
using DiplomMagistrProject.Application.Services.Fuzzy;
using DiplomMagistrProject.Application.Services.Motherboard;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.RAM
{
    public class RAMService : IRAMService
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly RAMCountModulesService _ramCountService;
        private readonly RAMFrequencyService _ramFrequencyService;
        private readonly RAMSingleModuleCapacityService _ramCapacityService;
        private readonly RAMPriceService _priceService;

        public RAMService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _ramCountService = new RAMCountModulesService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramFrequencyService = new RAMFrequencyService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramCapacityService = new RAMSingleModuleCapacityService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _priceService = new RAMPriceService(_context, creator.CreateDouble(FuzzyServiceCreator.FuzzyServiceType.Native));
        }

        public async Task<RAMDTO> Add(RAMDTO dto)
        {
            var foundedItem = await _context.RAMs
                .FirstOrDefaultAsync(item => item.Name == dto.Name && item.Manufacturer == dto.Manufacturer && item.Model == dto.Model); ;
            if (foundedItem != null) throw new ArgumentException($"Оперативная память с названием {dto.Name} уже существует");
            var count = await _ramCountService.GetOrAdd(dto.CountModules);
            var frequency = await _ramFrequencyService.GetOrAdd(dto.Frequency);
            var capacity = await _ramCapacityService.GetOrAdd(dto.SingleModuleCapacity);
            var price = await _priceService.GetOrAdd(dto.Price);
            var ramType = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID.Equals(dto.RAMTypeID));
            if (ramType == null) throw new ArgumentException($"Тип оперативной памяти не был найден");
            var newValue = new RAMEntity()
            {
                Name = dto.Name,
                Manufacturer = dto.Manufacturer,
                Model = dto.Model,
                CountModulesID = count.ID,
                FrequencyID = frequency.ID,
                SingleModuleCapacityID = capacity.ID,
                PriceID = price.ID,
                RAMTypeID = ramType.ID
            };
            await _context.RAMs.AddAsync(newValue);
            await _context.SaveChangesAsync();
            return await GetByID(newValue.ID);
        }

        public async Task<IEnumerable<RAMDTO>> GetAll()
        {
            var list = await _context.RAMs
                .Include(item => item.CountModules)
                .Include(item => item.SingleModuleCapacity)
                .Include(item => item.Frequency)
                .Include(item => item.Price)
                .Include(item => item.RAMType)
                .ToListAsync();
            var result = new List<RAMDTO>();
            foreach (var item in list)
            {
                result.Add(new RAMDTO(item));
            }
            return result;
        }

        public async Task<IEnumerable<RAMDTO>> GetAllSearch(string searchTerm)
        {
            try
            {
                var query = _context.RAMs
                .Include(item => item.CountModules)
                .Include(item => item.SingleModuleCapacity)
                .Include(item => item.Frequency)
                .Include(item => item.Price)
                .Include(item => item.RAMType)
                .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(c => c.Name.ToLower().Contains(searchTerm));
                }

                query = query.OrderBy(c => c.Name);
                var cpus = await query.ToListAsync();
                return cpus.Select(item => new RAMDTO(item)).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<RAMDTO> GetByID(int id)
        {
            var founded = await _context.RAMs
                .Include(item => item.CountModules)
                .Include(item => item.SingleModuleCapacity)
                .Include(item => item.Frequency)
                .Include(item => item.Price)
                .Include(item => item.RAMType)
                .FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Оперативная память не найдена");
            return new RAMDTO(founded);
        }

        public async Task Remove(int id)
        {
            var founded = await _context.RAMs.FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Не удалось удалить оперативную память. Оперативная память не найдена");
            _context.RAMs.Remove(founded);
            await _context.SaveChangesAsync();
        }

        public async Task<RAMDTO> Update(RAMDTO dto)
        {
            var founded = await _context.RAMs.FirstOrDefaultAsync(item => item.ID == dto.ID);
            if (founded == null)
                throw new Exception($"Невозможно изменить оперативную память. Оперативная память не найдена");
            var count = await _ramCountService.GetOrAdd(dto.CountModules);
            var frequency = await _ramFrequencyService.GetOrAdd(dto.Frequency);
            var capacity = await _ramCapacityService.GetOrAdd(dto.SingleModuleCapacity);
            var price = await _priceService.GetOrAdd(dto.Price);
            var ramType = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID.Equals(dto.RAMTypeID));
            if (ramType == null) throw new ArgumentException($"Тип оперативной памяти не был найден");
            founded.Name = dto.Name;
            founded.Manufacturer = dto.Manufacturer;
            founded.Model = dto.Model;
            founded.SingleModuleCapacityID = capacity.ID;
            founded.CountModulesID = count.ID;
            founded.FrequencyID = frequency.ID;
            founded.PriceID = price.ID;
            founded.RAMTypeID = ramType.ID;
            _context.RAMs.Update(founded);
            await _context.SaveChangesAsync();
            return await GetByID(founded.ID);
        }

    }
}
