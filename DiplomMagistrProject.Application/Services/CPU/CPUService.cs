using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.CPU;
using DiplomMagistrProject.Application.Services.Fuzzy;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.CPU;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.CPU
{
    public class CPUService : ICPUService
    {
        private readonly UpgradePCApplicationContext _context;
        private CPUBaseFrequenciesService _frequencyService;
        private CPUCoreCountiesService _coreCountiesService;
        private CPUThreadsCountiesService _threadsCountiesService;

        public CPUService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _frequencyService = new CPUBaseFrequenciesService(context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _coreCountiesService = new CPUCoreCountiesService(context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));
            _threadsCountiesService = new CPUThreadsCountiesService(context, creator.Create(FuzzyServiceCreator.FuzzyServiceType.Native));

        }

        public async Task Add(CPUDTO cpu)
        {
            var foundedItem = await _context.CPUs
                .Include(item => item.Socket)
                .Include(item => item.CountCores)
                .Include(item => item.CountThreads)
                .Include(item => item.BaseFrequency)
                .Include(item => item.RAMType)
                .FirstOrDefaultAsync(item => 
                item.Name == cpu.Name &&
                item.Manufacturer == cpu.Manufacturer &&
                item.Model == cpu.Model &&
                item.Socket.Name == cpu.SocketName &&
                item.CountCores.Value == cpu.CountCores &&
                item.CountThreads.Value == cpu.CountThreads &&
                item.BaseFrequency.Value == cpu.BaseFrequency &&
                item.RAMTypeID == cpu.RAMTypeID
            );
            if (foundedItem != null) throw new ArgumentException($"Процессор с названием {cpu.Name} уже существует");
            var socket = await GetOrAddByName(_context.Sockets, cpu.SocketName);
            var countCores = await _coreCountiesService.GetOrAdd(cpu.CountCores);
            var countThreads = await _threadsCountiesService.GetOrAdd(cpu.CountThreads);
            var baseFrequency = await _frequencyService.GetOrAdd(cpu.BaseFrequency);
            var ramType = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID.Equals(cpu.RAMTypeID));
            if (ramType == null) throw new ArgumentException($"Тип оперативной памяти не был найден");
            CPUEntity newValue = new CPUEntity()
            {
                Name = cpu.Name,
                Manufacturer = cpu.Manufacturer,
                Model = cpu.Model,
                SocketID = socket.ID,
                CountCoresID = countCores.ID,
                CountThreadsID = countThreads.ID,
                BaseFrequencyID = baseFrequency.ID,
                RAMTypeID = ramType.ID
            };
            await _context.CPUs.AddAsync(newValue);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CPUEntity>> GetAll()
        {
            return await _context.CPUs
                .Include(item => item.Socket)
                .Include(item => item.CountCores)
                .Include(item => item.CountThreads)
                .Include(item => item.BaseFrequency)
                .Include(item => item.RAMType)
                .ToListAsync();
        }

        public async Task<CPUEntity?> GetByID(int id)
        {
            return await _context.CPUs
                .Include(item => item.Socket)
                .Include(item => item.CountCores)
                .Include(item => item.CountThreads)
                .Include(item => item.BaseFrequency)
                .Include(item => item.RAMType)
                .FirstOrDefaultAsync(c => c.ID == id);
            
        }

        public async Task Remove(int id)
        {
            var cpuByID = await GetByID(id);
            if (cpuByID == null)
                return;
            _context.CPUs.Remove(cpuByID);
            await _context.SaveChangesAsync();
        }

        public async Task Update(CPUDTO cpu)
        {
            var foundedItem = await _context.CPUs
                .Include(item => item.Socket)
                .Include(item => item.CountCores)
                .Include(item => item.CountThreads)
                .Include(item => item.BaseFrequency)
                .Include(item => item.RAMType)
                .FirstOrDefaultAsync(item => item.ID == cpu.ID);
            if (foundedItem == null) throw new ArgumentException($"Процессор  {cpu.ID}:{cpu.Name}");
            var socket = await GetOrAddByName(_context.Sockets, cpu.SocketName);
            var countCores = await _coreCountiesService.GetOrAdd(cpu.CountCores);
            var countThreads = await _threadsCountiesService.GetOrAdd(cpu.CountThreads);
            var baseFrequency = await _frequencyService.GetOrAdd(cpu.BaseFrequency);
            var ramType = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID.Equals(cpu.RAMTypeID));
            if (ramType == null) throw new ArgumentException($"Тип оперативной памяти не был найден");
            foundedItem.Name = cpu.Name;
            foundedItem.Manufacturer = cpu.Manufacturer;
            foundedItem.Model = cpu.Model;
            foundedItem.SocketID = socket.ID;
            foundedItem.CountCoresID = countCores.ID;
            foundedItem.CountThreadsID = countThreads.ID;
            foundedItem.BaseFrequencyID = baseFrequency.ID;
            foundedItem.RAMTypeID = ramType.ID;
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
