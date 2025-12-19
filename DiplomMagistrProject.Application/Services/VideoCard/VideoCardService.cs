using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.VideoCards;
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
        private readonly VCPriceService _priceService;

        public VideoCardService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _videoMemoryService = new VCCapacityVideoMemoryService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _monitorsService = new VCCountMonitorsService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _throughputService = new VCMaxThroughputCapacityService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _frequencyService = new VCMemoryFrequencyService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _gpuService = new GPUService(_context);
            _priceService = new VCPriceService(_context, creator.CreateDouble(FuzzyServiceCreator.FuzzyServiceType.Native));
        }

        public async Task<VideoCardDTO> Add(VideoCardDTO dto)
        {
            var foundedItem = await _context.VideoCards
                .FirstOrDefaultAsync(item => item.Name == dto.Name && item.Manufacturer == dto.Manufacturer && item.Model == dto.Model); ;
            if (foundedItem != null) throw new ArgumentException($"Видеокарта с названием {dto.Name} уже существует");
            var pcie = await GetOrAddByName(_context, _context.PCIEInterfaces, dto.PCIEInterface);
            var videoMemory = await _videoMemoryService.GetOrAdd(dto.CapacityVideoMemory);
            var monitors = await _monitorsService.GetOrAdd(dto.CountMonitors);
            var throughput = await _throughputService.GetOrAdd(dto.MaxThroughputCapacity);
            var frequency = await _frequencyService.GetOrAdd(dto.MemoryFrequency);
            var price = await _priceService.GetOrAdd(dto.Price);
            var gpu = await _context.GPUs.FirstOrDefaultAsync(item => item.ID == dto.GPUID);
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
                PriceID = price.ID,
                GPUID = gpu.ID
            };
            await _context.VideoCards.AddAsync(newValue);
            await _context.SaveChangesAsync();
            return await GetByID(newValue.ID);
        }

        public async Task<IEnumerable<VideoCardDTO>> GetAll()
        {
            var list = await _context.VideoCards
                .Include(item => item.PCIEInterface)
                .Include(item => item.CapacityVideoMemory)
                .Include(item => item.CountMonitors)
                .Include(item => item.MaxThroughputCapacity)
                .Include(item => item.MemoryFrequency)
                .Include(item => item.Price)
                .Include(item => item.GPU)
                .Include(item => item.GPU).ThenInclude(item => item.BaseFrequency)
                .Include(item => item.GPU).ThenInclude(item => item.CountUniversalProcessors)
                .Include(item => item.GPU).ThenInclude(item => item.CountTexturerBlocks)
                .Include(item => item.GPU).ThenInclude(item => item.CountRasterizationBlocks)
                .Include(item => item.GPU).ThenInclude(item => item.CountRTCores)
                .Include(item => item.GPU).ThenInclude(item => item.CountTensorCores)
                .ToListAsync();
            var result = new List<VideoCardDTO>();
            foreach (var item in list)
            {
                result.Add(new VideoCardDTO(item));
            }
            return result;
        }

        public async Task<IEnumerable<VideoCardDTO>> GetAllSearch(string searchTerm)
        {
            try
            {
                var query = _context.VideoCards
                .Include(item => item.PCIEInterface)
                .Include(item => item.CapacityVideoMemory)
                .Include(item => item.CountMonitors)
                .Include(item => item.MaxThroughputCapacity)
                .Include(item => item.MemoryFrequency)
                .Include(item => item.Price)
                .Include(item => item.GPU)
                .Include(item => item.GPU).ThenInclude(item => item.BaseFrequency)
                .Include(item => item.GPU).ThenInclude(item => item.CountUniversalProcessors)
                .Include(item => item.GPU).ThenInclude(item => item.CountTexturerBlocks)
                .Include(item => item.GPU).ThenInclude(item => item.CountRasterizationBlocks)
                .Include(item => item.GPU).ThenInclude(item => item.CountRTCores)
                .Include(item => item.GPU).ThenInclude(item => item.CountTensorCores)
                .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(c => c.Name.ToLower().Contains(searchTerm));
                }

                query = query.OrderBy(c => c.Name);
                var cpus = await query.ToListAsync();
                return cpus.Select(item => new VideoCardDTO(item)).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<VideoCardDTO> GetByID(int id)
        {
            var founded = await _context.VideoCards
                .Include(item => item.PCIEInterface)
                .Include(item => item.CapacityVideoMemory)
                .Include(item => item.CountMonitors)
                .Include(item => item.MaxThroughputCapacity)
                .Include(item => item.MemoryFrequency)
                .Include(item => item.Price)
                .Include(item => item.GPU)
                .Include(item => item.GPU).ThenInclude(item => item.BaseFrequency)
                .Include(item => item.GPU).ThenInclude(item => item.CountUniversalProcessors)
                .Include(item => item.GPU).ThenInclude(item => item.CountTexturerBlocks)
                .Include(item => item.GPU).ThenInclude(item => item.CountRasterizationBlocks)
                .Include(item => item.GPU).ThenInclude(item => item.CountRTCores)
                .Include(item => item.GPU).ThenInclude(item => item.CountTensorCores)
                .FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Видеокарта не найдена");
            return new VideoCardDTO(founded);
        }

        public async Task Remove(int id)
        {
            var founded = await _context.VideoCards.FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Не удалось удалить видеокарту. Видеокарта не найдена");
            _context.VideoCards.Remove(founded);
            await _context.SaveChangesAsync();
        }

        public async Task<VideoCardDTO> Update(VideoCardDTO dto)
        {
            var founded = await _context.VideoCards.FirstOrDefaultAsync(item => item.ID == dto.ID);
            if (founded == null)
                throw new Exception($"Невозможно изменить видеокарту. Видеокарта не был найдена");
            var pcie = await GetOrAddByName(_context, _context.PCIEInterfaces, dto.PCIEInterface);
            var videoMemory = await _videoMemoryService.GetOrAdd(dto.CapacityVideoMemory);
            var monitors = await _monitorsService.GetOrAdd(dto.CountMonitors);
            var throughput = await _throughputService.GetOrAdd(dto.MaxThroughputCapacity);
            var frequency = await _frequencyService.GetOrAdd(dto.MemoryFrequency);
            var price = await _priceService.GetOrAdd(dto.Price);
            var gpu = await _context.GPUs.FirstOrDefaultAsync(item => item.ID == dto.GPUID);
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
            founded.PriceID = price.ID;
            founded.GPUID = gpu.ID;
            _context.VideoCards.Update(founded);
            await _context.SaveChangesAsync();
            return await GetByID(founded.ID);
        }

        private async Task<T> GetOrAddByName<T>(DbContext context, DbSet<T> db, string name) where T : class, IEntityWithName, new()
        {
            var value = await db.FirstOrDefaultAsync(item => item.Name.ToLower() == name.ToLower());
            if (value != null) return value;
            T newValue = new T { Name = name };
            db.Add(newValue);
            await context.SaveChangesAsync();
            return newValue;
        }
    }
}
