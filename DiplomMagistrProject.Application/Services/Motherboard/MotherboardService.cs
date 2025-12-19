using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.Motherboard;
using DiplomMagistrProject.Application.Services.CPU;
using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.Services.Fuzzy;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.Motherboard
{
    public class MotherboardService : IMotherboardService
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly MBCountM2SlotsService _m2Service;
        private readonly MBCountPCIEX16SlotsService _countPCIEX16Service;
        private readonly MBCountSATASlotsService _sataService;
        private readonly MBMaxRAMValueService _ramValuesService;
        private readonly MBRAMCountSlotsService _ramSlotsService;
        private readonly MBRAMFrequencyService _ramFrequencyService;
        private readonly MBPriceService _priceService;

        public MotherboardService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _m2Service = new MBCountM2SlotsService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _countPCIEX16Service = new MBCountPCIEX16SlotsService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _sataService = new MBCountSATASlotsService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramValuesService = new MBMaxRAMValueService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramSlotsService = new MBRAMCountSlotsService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramFrequencyService = new MBRAMFrequencyService(_context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _priceService = new MBPriceService(_context, creator.CreateDouble(FuzzyServiceCreator.FuzzyServiceType.Native));
        }
        public async Task<MotherboardDTO> Add(MotherboardDTO dto)
        {
            var foundedItem = await _context.Motherboards
                .FirstOrDefaultAsync(item =>
                item.Name == dto.Name &&
                item.Manufacturer == dto.Manufacturer &&
                item.Model == dto.Model);
            if (foundedItem != null) throw new ArgumentException($"Материнская плата с названием {dto.Name} уже существует");
            var socket = await GetOrAddByName(_context, _context.Sockets, dto.Socket);
            var size = await GetOrAddByName(_context, _context.MBSizes, dto.Size);
            var pcieInterface = await GetOrAddByName(_context, _context.PCIEInterfaces, dto.PCIEInterface);
            var ramCountSlots = await _ramSlotsService.GetOrAdd(dto.RAMCountSlots);
            var ramValue = await _ramValuesService.GetOrAdd(dto.MaxRAMValue);
            var ramFrequency = await _ramFrequencyService.GetOrAdd(dto.MaxRAMFrequency);
            var countPCIEX16Slots = await _countPCIEX16Service.GetOrAdd(dto.CountPCIEX16Slots);
            var countM2 = await _m2Service.GetOrAdd(dto.CountM2Slots);
            var countSATA = await _sataService.GetOrAdd(dto.CountSATASlots);
            var price = await _priceService.GetOrAdd(dto.Price);
            var ramType = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID.Equals(dto.RAMTypeID));
            if (ramType == null) throw new ArgumentException($"Тип оперативной памяти не был найден");
            var newValue = new MotherboardEntity()
            {
                Name = dto.Name,
                Manufacturer = dto.Manufacturer,
                Model = dto.Model,
                SocketID = socket.ID,
                SizeID = size.ID,
                RAMCountSlotsID = ramCountSlots.ID,
                MaxRAMValueID = ramValue.ID,
                MaxRAMFrequencyID = ramFrequency.ID,
                PCIEInterfaceID = pcieInterface.ID,
                CountPCIEX16SlotsID = countPCIEX16Slots.ID,
                CountM2SlotsID = countM2.ID,
                CountSATASlotsID = countSATA.ID,
                PriceID = price.ID,
                RAMTypeID = ramType.ID
            };
            await _context.Motherboards.AddAsync(newValue);
            await _context.SaveChangesAsync();
            return await GetByID(newValue.ID);
        }

        public async Task<IEnumerable<MotherboardDTO>> GetAll()
        {
            var list = await _context.Motherboards
                .Include(item => item.Socket)
                .Include(item => item.Size)
                .Include(item => item.RAMCountSlots)
                .Include(item => item.MaxRAMValue)
                .Include(item => item.MaxRAMFrequecy)
                .Include(item => item.PCIEInterface)
                .Include(item => item.CountPCIEX16Slots)
                .Include(item => item.CountM2Slots)
                .Include(item => item.CountSATASlots)
                .Include(item => item.Price)
                .Include(item => item.RAMType)
                .ToListAsync();
            var result = new List<MotherboardDTO>();
            foreach (var item in list)
            {
                result.Add(new MotherboardDTO(item));
            }
            return result;
        }

        public async Task<IEnumerable<MotherboardDTO>> GetAllSearch(string searchTerm)
        {
            try
            {
                var query = _context.Motherboards
                .Include(item => item.Socket)
                .Include(item => item.Size)
                .Include(item => item.RAMCountSlots)
                .Include(item => item.MaxRAMValue)
                .Include(item => item.MaxRAMFrequecy)
                .Include(item => item.PCIEInterface)
                .Include(item => item.CountPCIEX16Slots)
                .Include(item => item.CountM2Slots)
                .Include(item => item.CountSATASlots)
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
                return cpus.Select(item => new MotherboardDTO(item)).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<MotherboardDTO> GetByID(int id)
        {
            var founded = await _context.Motherboards
                .Include(item => item.Socket)
                .Include(item => item.Size)
                .Include(item => item.RAMCountSlots)
                .Include(item => item.MaxRAMValue)
                .Include(item => item.MaxRAMFrequecy)
                .Include(item => item.PCIEInterface)
                .Include(item => item.CountPCIEX16Slots)
                .Include(item => item.CountM2Slots)
                .Include(item => item.CountSATASlots)
                .Include(item => item.Price)
                .Include(item => item.RAMType)
                .FirstOrDefaultAsync(c => c.ID == id);
            if (founded == null)
                throw new Exception($"Материнская плата не найдена");
            return new MotherboardDTO(founded);

        }

        public async Task Remove(int id)
        {
            var founded = await _context.Motherboards.FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                throw new Exception($"Не удалось удалить. Материнская плата не найдена");
            _context.Motherboards.Remove(founded);
            await _context.SaveChangesAsync();
        }

        public async Task<MotherboardDTO> Update(MotherboardDTO dto)
        {
            var foundedItem = await _context.Motherboards
                .Include(item => item.Socket)
                .Include(item => item.Size)
                .Include(item => item.RAMCountSlots)
                .Include(item => item.MaxRAMValue)
                .Include(item => item.MaxRAMFrequecy)
                .Include(item => item.PCIEInterface)
                .Include(item => item.CountPCIEX16Slots)
                .Include(item => item.CountM2Slots)
                .Include(item => item.CountSATASlots)
                .Include(item => item.Price)
                .Include(item => item.RAMType)
                .FirstOrDefaultAsync(item => item.ID == dto.ID);
            if (foundedItem == null) throw new ArgumentException($"Материнская плата {dto.ID}:{dto.Name}");
            var socket = await GetOrAddByName(_context, _context.Sockets, dto.Socket);
            var size = await GetOrAddByName(_context, _context.MBSizes, dto.Size);
            var pcieInterface = await GetOrAddByName(_context, _context.PCIEInterfaces, dto.PCIEInterface);
            var ramCountSlots = await _ramSlotsService.GetOrAdd(dto.RAMCountSlots);
            var ramValue = await _ramValuesService.GetOrAdd(dto.MaxRAMValue);
            var ramFrequency = await _ramFrequencyService.GetOrAdd(dto.MaxRAMFrequency);
            var countPCIEX16Slots = await _countPCIEX16Service.GetOrAdd(dto.CountPCIEX16Slots);
            var countM2 = await _m2Service.GetOrAdd(dto.CountM2Slots);
            var countSATA = await _sataService.GetOrAdd(dto.CountSATASlots);
            var price = await _priceService.GetOrAdd(dto.Price);
            var ramType = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID.Equals(dto.RAMTypeID));
            if (ramType == null) throw new ArgumentException($"Тип оперативной памяти не был найден");
            foundedItem.Name = dto.Name;
            foundedItem.Manufacturer = dto.Manufacturer;
            foundedItem.Model = dto.Model;
            foundedItem.SocketID = socket.ID;
            foundedItem.SizeID = size.ID;
            foundedItem.RAMTypeID = ramType.ID;
            foundedItem.RAMCountSlotsID = ramCountSlots.ID;
            foundedItem.MaxRAMValueID = ramValue.ID;
            foundedItem.MaxRAMFrequencyID = ramFrequency.ID;
            foundedItem.PCIEInterfaceID = pcieInterface.ID;
            foundedItem.CountPCIEX16SlotsID = countPCIEX16Slots.ID;
            foundedItem.CountM2SlotsID = countM2.ID;
            foundedItem.CountSATASlotsID = countSATA.ID;
            foundedItem.PriceID = price.ID;
            _context.Motherboards.Update(foundedItem);
            await _context.SaveChangesAsync();
            return await GetByID(foundedItem.ID);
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
