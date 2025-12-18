using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.CPU;
using DiplomMagistrProject.Application.Models.Motherboard;
using DiplomMagistrProject.Application.Services.CPU;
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

        public MotherboardService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _m2Service = new MBCountM2SlotsService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _countPCIEX16Service = new MBCountPCIEX16SlotsService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _sataService = new MBCountSATASlotsService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramValuesService = new MBMaxRAMValueService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramSlotsService = new MBRAMCountSlotsService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _ramFrequencyService = new MBRAMFrequencyService(_context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
        }
        public async Task Add(MotherboardDTO dto)
        {
            var foundedItem = await _context.Motherboards
                .FirstOrDefaultAsync(item =>
                item.Name == dto.Name &&
                item.Manufacturer == dto.Manufacturer &&
                item.Model == dto.Model
            );
            if (foundedItem != null) throw new ArgumentException($"Материнская плата с названием {dto.Name} уже существует");
            var socket = await GetOrAddByName(_context.Sockets, dto.Socket);
            var size = await GetOrAddByName(_context.MBSizes, dto.Size);
            var pcieInterface = await GetOrAddByName(_context.PCIEInterfaces, dto.PCIEInterface);
            var ramCountSlots = await _ramSlotsService.GetOrAdd(dto.RAMCountSlots);
            var ramValue = await _ramValuesService.GetOrAdd(dto.MaxRAMValue);
            var ramFrequency = await _ramFrequencyService.GetOrAdd(dto.MaxRAMFrequency);
            var countPCIEX16Slots = await _countPCIEX16Service.GetOrAdd(dto.CountPCIEX16Slots);
            var countM2 = await _m2Service.GetOrAdd(dto.CountM2Slots);
            var countSATA = await _sataService.GetOrAdd(dto.CountSATASlots);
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
                RAMTypeID = ramType.ID
            };
            await _context.Motherboards.AddAsync(newValue);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<MotherboardEntity>> GetAll()
        {
            return await _context.Motherboards
                .Include(item => item.Socket)
                .Include(item => item.Size)
                .Include(item => item.RAMCountSlots)
                .Include(item => item.MaxRAMValue)
                .Include(item => item.MaxRAMFrequecy)
                .Include(item => item.PCIEInterface)
                .Include(item => item.CountPCIEX16Slots)
                .Include(item => item.CountM2Slots)
                .Include(item => item.CountSATASlots)
                .Include(item => item.RAMType)
                .ToListAsync();
        }

        public async Task<MotherboardEntity?> GetByID(int id)
        {
            return await _context.Motherboards
                .Include(item => item.Socket)
                .Include(item => item.Size)
                .Include(item => item.RAMCountSlots)
                .Include(item => item.MaxRAMValue)
                .Include(item => item.MaxRAMFrequecy)
                .Include(item => item.PCIEInterface)
                .Include(item => item.CountPCIEX16Slots)
                .Include(item => item.CountM2Slots)
                .Include(item => item.CountSATASlots)
                .Include(item => item.RAMType)
                .FirstOrDefaultAsync(c => c.ID == id);

        }

        public async Task Remove(int id)
        {
            var founded = await GetByID(id);
            if (founded == null)
                return;
            _context.Motherboards.Remove(founded);
            await _context.SaveChangesAsync();
        }

        public async Task Update(MotherboardDTO dto)
        {
            var foundedItem = await _context.Motherboards
                .FirstOrDefaultAsync(item => item.ID == dto.ID);
            if (foundedItem == null) throw new ArgumentException($"Материнская плата {dto.ID}:{dto.Name}");
            var socket = await GetOrAddByName(_context.Sockets, dto.Socket);
            var size = await GetOrAddByName(_context.MBSizes, dto.Size);
            var pcieInterface = await GetOrAddByName(_context.PCIEInterfaces, dto.PCIEInterface);
            var ramCountSlots = await _ramSlotsService.GetOrAdd(dto.RAMCountSlots);
            var ramValue = await _ramValuesService.GetOrAdd(dto.MaxRAMValue);
            var ramFrequency = await _ramFrequencyService.GetOrAdd(dto.MaxRAMFrequency);
            var countPCIEX16Slots = await _countPCIEX16Service.GetOrAdd(dto.CountPCIEX16Slots);
            var countM2 = await _m2Service.GetOrAdd(dto.CountM2Slots);
            var countSATA = await _sataService.GetOrAdd(dto.CountSATASlots);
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
            _context.Motherboards.Update(foundedItem);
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
