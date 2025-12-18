using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.RAMs;
using DiplomMagistrProject.Application.Models.VideoCards;
using DiplomMagistrProject.Application.Services.Fuzzy;
using DiplomMagistrProject.Application.Services.RAM;
using DiplomMagistrProject.Application.Services.VideoCard.GPU;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.VideoCard
{
    public class VideoCardService : IVideoCardService
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly VCCapacityVideoMemoryService _videoMemoryService;
        private readonly VCCountMonitorsService _monitorsService;
        private readonly VCMaxThroughputCapacityService _throughputService;
        private readonly VCMemoryFrequencyService _frequencyService;
        private readonly GPUService _gpuService;

        public VideoCardService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _videoMemoryService = new VCCapacityVideoMemoryService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _monitorsService = new VCCountMonitorsService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _throughputService = new VCMaxThroughputCapacityService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _frequencyService = new VCMemoryFrequencyService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _gpuService = new GPUService(_context);
        }

        public async Task Add(VideoCardDTO dto)
        {
            var foundedItem = await _context.VideoCards
                .FirstOrDefaultAsync(item => item.Name == dto.Name && item.Manufacturer == dto.Manufacturer && item.Model == dto.Model); ;
            if (foundedItem != null) throw new ArgumentException($"Видеокарта с названием {dto.Name} уже существует");
            var pcie = await GetOrAddByName(_context.PCIEInterfaces, dto.PCIEInterface);
            var videoMemory = await _videoMemoryService.GetOrAdd(dto.CapacityVideoMemory);
            var monitors = await _monitorsService.GetOrAdd(dto.CountMonitors);
            var throughput = await _throughputService.GetOrAdd(dto.MaxThroughputCapacity);
            var frequency = await _frequencyService.GetOrAdd(dto.MemoryFrequency);
            var gpu = await _gpuService.GetByID(dto.GPUID);
            if (gpu == null) throw new ArgumentException($"Видеочип не был найден");
            var newValue = new VideoCardEntity()
            {
                Name = dto.Name,
                Manufacturer = dto.Manufacturer,
                Model = dto.Model,
                PCIEInterfaceID = pcie.ID,
                CountPCIELines = dto.CountPCIELines,
                RecommendedBlockPower = dto.RecommendedBlockPower,
                CountPinsAdditionalPower = dto.CountPinsAdditionalPower,
                CapacityVideoMemoryID = videoMemory.ID,
                CountMonitorsID = monitors.ID,
                MaxThroughputCapacityID = throughput.ID,
                MemoryFrequencyID = frequency.ID,
                GPUID = gpu.ID
            };
            await _context.VideoCards.AddAsync(newValue);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<VideoCardEntity>> GetAll()
        {
            return await _context.VideoCards
                .Include(item => item.CapacityVideoMemory)
                .Include(item => item.CountMonitors)
                .Include(item => item.MaxThroughputCapacity)
                .Include(item => item.MemoryFrequency)
                .Include(item => item.GPU)
                .ToListAsync();
        }

        public async Task<VideoCardEntity?> GetByID(int id)
        {
            return await _context.VideoCards
                .Include(item => item.CapacityVideoMemory)
                .Include(item => item.CountMonitors)
                .Include(item => item.MaxThroughputCapacity)
                .Include(item => item.MemoryFrequency)
                .Include(item => item.GPU)
                .FirstOrDefaultAsync(item => item.ID == id);
        }

        public async Task Remove(int id)
        {
            var founded = await _context.VideoCards.FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Не удалось удалить видеокарту. Видеокарта не найдена");
            _context.VideoCards.Remove(founded);
            await _context.SaveChangesAsync();
        }

        public async Task Update(VideoCardDTO dto)
        {
            var founded = await _context.VideoCards.FirstOrDefaultAsync(item => item.ID == dto.ID);
            if (founded == null)
                throw new Exception($"Невозможно изменить видеокарту. Видеокарта не был найдена");
            var pcie = await GetOrAddByName(_context.PCIEInterfaces, dto.PCIEInterface);
            var videoMemory = await _videoMemoryService.GetOrAdd(dto.CapacityVideoMemory);
            var monitors = await _monitorsService.GetOrAdd(dto.CountMonitors);
            var throughput = await _throughputService.GetOrAdd(dto.MaxThroughputCapacity);
            var frequency = await _frequencyService.GetOrAdd(dto.MemoryFrequency);
            var gpu = await _gpuService.GetByID(dto.GPUID);
            if (gpu == null) throw new ArgumentException($"Видеочип не был найден");
            founded.Name = dto.Name;
            founded.Manufacturer = dto.Manufacturer;
            founded.Model = dto.Model;
            founded.PCIEInterfaceID = pcie.ID;
            founded.CountPCIELines = dto.CountPCIELines;
            founded.RecommendedBlockPower = dto.RecommendedBlockPower;
            founded.CountPinsAdditionalPower = dto.CountPinsAdditionalPower;
            founded.CapacityVideoMemoryID = videoMemory.ID;
            founded.CountMonitorsID = monitors.ID;
            founded.MaxThroughputCapacityID = throughput.ID;
            founded.MemoryFrequencyID = frequency.ID;
            founded.GPUID = gpu.ID;
            _context.VideoCards.Update(founded);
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
