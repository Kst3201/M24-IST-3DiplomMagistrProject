using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models.Components.VideoCards.GPUs;
using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.Services.Fuzzy;
using DiplomMagistrProject.Application.Services.RAM;
using Humanizer;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.VideoCard.GPU
{
    public class GPUService : IGPUService
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly GPUBaseFrequencyService _frequencyService;
        private readonly GPUCountRasterizationBlocksService _rasterService;
        private readonly GPUCountRTCoresService _rtCoresService;
        private readonly GPUCountTensorCoresService _tensorService;
        private readonly GPUCountTexturerBlocksService _texturerService;
        private readonly GPUCountUniversalProcessorsService _universalService;

        public GPUService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _frequencyService = new GPUBaseFrequencyService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _rasterService = new GPUCountRasterizationBlocksService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _rtCoresService = new GPUCountRTCoresService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _tensorService = new GPUCountTensorCoresService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _texturerService = new GPUCountTexturerBlocksService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _universalService = new GPUCountUniversalProcessorsService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
        }

        public async Task<GPUDTO> Add(GPUDTO dto)
        {
            var foundedItem = await _context.GPUs
                .FirstOrDefaultAsync(item => item.Name == dto.Name && item.Manufacturer == dto.Manufacturer && item.Model == dto.Model); ;
            if (foundedItem != null) throw new ArgumentException($"Видеочип с названием {dto.Name} уже существует");
            var frequency = await _frequencyService.GetOrAdd(dto.BaseFrequency);
            var universal = await _universalService.GetOrAdd(dto.CountUniversalProcessors);
            var texturerBlocks = await _texturerService.GetOrAdd(dto.CountTexturerBlocks);
            var rasterizationBlocks = await _rasterService.GetOrAdd(dto.CountRasterizationBlocks);
            var rtCores = await _rtCoresService.GetOrAdd(dto.CountRTCores);
            var tensor = await _tensorService.GetOrAdd(dto.CountTensorCores);
            var newValue = new GPUEntity()
            {
                Name = dto.Name,
                Manufacturer = dto.Manufacturer,
                Model = dto.Model,
                BaseFrequencyID = frequency.ID,
                CountUniversalProcessorsID = universal.ID,
                CountTexturerBlocksID = texturerBlocks.ID,
                CountRasterizationBlocksID = rasterizationBlocks.ID,
                CountRTCoresID = rtCores.ID,
                CountTensorCoresID = tensor.ID
            };
            await _context.GPUs.AddAsync(newValue);
            await _context.SaveChangesAsync();
                
            return await GetByID(newValue.ID);
        }

        public async Task<IEnumerable<GPUDTO>> GetAll()
        {
            var list = await _context.GPUs
                .Include(item => item.BaseFrequency)
                .Include(item => item.CountUniversalProcessors)
                .Include(item => item.CountTexturerBlocks)
                .Include(item => item.CountRasterizationBlocks)
                .Include(item => item.CountRTCores)
                .Include(item => item.CountTensorCores)
                .ToListAsync();
            var result = new List<GPUDTO>();
            foreach (var item in list)
            {
                result.Add(new GPUDTO(item));
            }
            return result;
        }

        public async Task<IEnumerable<GPUDTO>> GetAllSearch(string searchTerm)
        {
            try
            {
                var query = _context.GPUs
                .Include(item => item.BaseFrequency)
                .Include(item => item.CountUniversalProcessors)
                .Include(item => item.CountTexturerBlocks)
                .Include(item => item.CountRasterizationBlocks)
                .Include(item => item.CountRTCores)
                .Include(item => item.CountTensorCores)
                .AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.ToLower();
                    query = query.Where(c => c.Name.ToLower().Contains(searchTerm));
                }

                query = query.OrderBy(c => c.Name);
                var cpus = await query.ToListAsync();
                return cpus.Select(item => new GPUDTO(item)).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<GPUDTO> GetByID(int id)
        {
            var founded = await _context.GPUs
                .Include(item => item.BaseFrequency)
                .Include(item => item.CountUniversalProcessors)
                .Include(item => item.CountTexturerBlocks)
                .Include(item => item.CountRasterizationBlocks)
                .Include(item => item.CountRTCores)
                .Include(item => item.CountTensorCores)
                .FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Видеочип не найден");
            return new GPUDTO(founded);
        }

        public async Task Remove(int id)
        {
            var founded = await _context.GPUs.FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Не удалось удалить видеочип. Видеочип не найден");
            _context.GPUs.Remove(founded);
            await _context.SaveChangesAsync();
        }

        public async Task<GPUDTO> Update(GPUDTO dto)
        {
            var founded = await _context.GPUs.FirstOrDefaultAsync(item => item.ID == dto.ID);
            if (founded == null)
                throw new Exception($"Невозможно изменить видеочип. Видеочип не был найден");
            var frequency = await _frequencyService.GetOrAdd(dto.BaseFrequency);
            var universal = await _universalService.GetOrAdd(dto.CountUniversalProcessors);
            var texturerBlocks = await _texturerService.GetOrAdd(dto.CountTexturerBlocks);
            var rasterizationBlocks = await _rasterService.GetOrAdd(dto.CountRasterizationBlocks);
            var rtCores = await _rtCoresService.GetOrAdd(dto.CountRTCores);
            var tensor = await _tensorService.GetOrAdd(dto.CountTensorCores);
            founded.Name = dto.Name;
            founded.Manufacturer = dto.Manufacturer;
            founded.Model = dto.Model;
            founded.BaseFrequencyID = frequency.ID;
            founded.CountUniversalProcessorsID = universal.ID;
            founded.CountTexturerBlocksID = texturerBlocks.ID;
            founded.CountRasterizationBlocksID = rasterizationBlocks.ID;
            founded.CountRTCoresID = rtCores.ID;
            founded.CountTensorCoresID = tensor.ID;
            _context.GPUs.Update(founded);
            await _context.SaveChangesAsync();
            return await GetByID(founded.ID);
        }
    }
}
