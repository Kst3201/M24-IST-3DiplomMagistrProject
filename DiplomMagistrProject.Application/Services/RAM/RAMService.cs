using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Drives;
using DiplomMagistrProject.Application.Models.RAMs;
using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.Services.Fuzzy;
using Humanizer;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.RAM
{
    public class RAMService : IRAMService
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly RAMCountModulesService _ramCountService;
        private readonly RAMFrequencyService _ramFrequencyService;
        private readonly RAMSingleModuleCapacityService _ramCapacityService;

        public RAMService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _ramCountService = new RAMCountModulesService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramFrequencyService = new RAMFrequencyService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramCapacityService = new RAMSingleModuleCapacityService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
        }

        public async Task Add(RAMDTO dto)
        {
            var foundedItem = await _context.RAMs
                .FirstOrDefaultAsync(item => item.Name == dto.Name && item.Manufacturer == dto.Manufacturer && item.Model == dto.Model); ;
            if (foundedItem != null) throw new ArgumentException($"Оперативная память с названием {dto.Name} уже существует");
            var count = await _ramCountService.GetOrAdd(dto.CountModules);
            var frequency = await _ramFrequencyService.GetOrAdd(dto.Frequency);
            var capacity = await _ramCapacityService.GetOrAdd(dto.SingleModuleCapacity);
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
                RAMTypeID = ramType.ID
            };
            await _context.RAMs.AddAsync(newValue);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<RAMEntity>> GetAll()
        {
            return await _context.RAMs
                .Include(item => item.CountModules)
                .Include(item => item.SingleModuleCapacity)
                .Include(item => item.Frequency)
                .Include(item => item.RAMType)
                .ToListAsync();
        }

        public async Task<RAMEntity?> GetByID(int id)
        {
            return await _context.RAMs
                .Include(item => item.CountModules)
                .Include(item => item.SingleModuleCapacity)
                .Include(item => item.Frequency)
                .Include(item => item.RAMType)
                .FirstOrDefaultAsync(item => item.ID == id);
        }

        public async Task Remove(int id)
        {
            var founded = await _context.RAMs.FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Не удалось удалить накопитель. Накопитель не найден");
            _context.RAMs.Remove(founded);
            await _context.SaveChangesAsync();
        }

        public async Task Update(RAMDTO dto)
        {
            var founded = await _context.RAMs.FirstOrDefaultAsync(item => item.ID == dto.ID);
            if (founded == null)
                throw new Exception($"Невозможно изменить накопитель. Накопитель не был найден");
            var count = await _ramCountService.GetOrAdd(dto.CountModules);
            var frequency = await _ramFrequencyService.GetOrAdd(dto.Frequency);
            var capacity = await _ramCapacityService.GetOrAdd(dto.SingleModuleCapacity);
            var ramType = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID.Equals(dto.RAMTypeID));
            if (ramType == null) throw new ArgumentException($"Тип оперативной памяти не был найден");
            founded.Name = dto.Name;
            founded.Manufacturer = dto.Manufacturer;
            founded.Model = dto.Model;
            founded.SingleModuleCapacityID = capacity.ID;
            founded.CountModulesID = count.ID;
            founded.FrequencyID = frequency.ID;
            founded.RAMTypeID = ramType.ID;
            _context.RAMs.Update(founded);
            await _context.SaveChangesAsync();
        }

    }
}
