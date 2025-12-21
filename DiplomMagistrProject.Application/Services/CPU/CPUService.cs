using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.Services.Fuzzy;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.CPU
{
    public class CPUService : ICPUService
    {
        private readonly UpgradePCApplicationContext _context;
        private CPUBaseFrequenciesService _frequencyService;
        private CPUCoreCountiesService _coreCountiesService;
        private CPUThreadsCountiesService _threadsCountiesService;
        private CPUPriceService _priceService;

        public CPUService(UpgradePCApplicationContext context)
        {
            _context = context;
            FuzzyServiceCreator creator = new FuzzyServiceCreator();
            _frequencyService = new CPUBaseFrequenciesService(context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _coreCountiesService = new CPUCoreCountiesService(context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _threadsCountiesService = new CPUThreadsCountiesService(context, creator.CreateInt(FuzzyServiceCreator.FuzzyServiceType.Native));
            _priceService = new CPUPriceService(context, creator.CreateDouble(FuzzyServiceCreator.FuzzyServiceType.Native));

        }

        public async Task<CPUDTO> Add(CPUDTO cpu)
        {
            try
            {
                var foundedItem = await _context.CPUs
                    .Include(item => item.Socket)
                    .Include(item => item.CountCores)
                    .Include(item => item.CountThreads)
                    .Include(item => item.BaseFrequency)
                    .Include(item => item.RAMType)
                    .Include(item => item.Price)
                    .FirstOrDefaultAsync(item =>
                    item.Name == cpu.Name &&
                    item.Manufacturer == cpu.Manufacturer &&
                    item.Model == cpu.Model);
                if (foundedItem != null) throw new ArgumentException($"Процессор с названием {cpu.Name} уже существует");
                var socket = await GetOrAddByName(_context, _context.Sockets, cpu.SocketName);
                var countCores = await _coreCountiesService.GetOrAdd(cpu.CountCores);
                var countThreads = await _threadsCountiesService.GetOrAdd(cpu.CountThreads);
                var baseFrequency = await _frequencyService.GetOrAdd(cpu.BaseFrequency);
                var price = await _priceService.GetOrAdd(cpu.Price);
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
                    PriceID = price.ID,
                    RAMTypeID = ramType.ID
                };
                await _context.CPUs.AddAsync(newValue);
                await _context.SaveChangesAsync();
                return await GetByID(newValue.ID);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw ex;
            }
        }

        public async Task<IEnumerable<CPUDTO>> GetAll()
        {
            var list = await _context.CPUs
                .Include(item => item.Socket)
                .Include(item => item.CountCores)
                .Include(item => item.CountThreads)
                .Include(item => item.BaseFrequency)
                .Include(item => item.Price)
                .Include(item => item.RAMType)
                .ToListAsync();
            List<CPUDTO> result = new List<CPUDTO>();
            foreach (var item in list)
            {
                result.Add(new CPUDTO(item));
            }
            return result;
        }

        public async Task<List<CPUDTO>> GetAllAsync(string searchTerm)
        {
            try
            {
                var query = _context.CPUs
                .Include(item => item.Socket)
                .Include(item => item.CountCores)
                .Include(item => item.CountThreads)
                .Include(item => item.BaseFrequency)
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
                return cpus.Select(item => new CPUDTO(item)).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<CPUDTO> GetByID(int id)
        {
            var item = await _context.CPUs
                .Include(item => item.Socket)
                .Include(item => item.CountCores)
                .Include(item => item.CountThreads)
                .Include(item => item.BaseFrequency)
                .Include(item => item.RAMType)
                .Include(item => item.Price)
                .FirstOrDefaultAsync(c => c.ID == id);
            if (item == null)
                throw new Exception($"Процессор не был найден");
            return new CPUDTO(item);
            
        }

        public async Task Remove(int id)
        {
            var cpuByID = await _context.CPUs.FirstOrDefaultAsync(c => c.ID == id);
            if (cpuByID == null)
                throw new Exception($"Удалить процессор не удалось. Процессор не был найден");
            _context.CPUs.Remove(cpuByID);
            await _context.SaveChangesAsync();
        }

        public async Task<CPUDTO> Update(CPUDTO cpu)
        {
            var foundedItem = await _context.CPUs
                .Include(item => item.Socket)
                .Include(item => item.CountCores)
                .Include(item => item.CountThreads)
                .Include(item => item.BaseFrequency)
                .Include(item => item.RAMType)
                .Include(item => item.Price)
                .FirstOrDefaultAsync(item => item.ID == cpu.ID);
            if (foundedItem == null) throw new ArgumentException($"Процессор  {cpu.ID}:{cpu.Name}");
            var socket = await GetOrAddByName(_context, _context.Sockets, cpu.SocketName);
            var countCores = await _coreCountiesService.GetOrAdd(cpu.CountCores);
            var countThreads = await _threadsCountiesService.GetOrAdd(cpu.CountThreads);
            var baseFrequency = await _frequencyService.GetOrAdd(cpu.BaseFrequency);
            var price = await _priceService.GetOrAdd(cpu.Price);
            var ramType = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID.Equals(cpu.RAMTypeID));
            if (ramType == null) throw new ArgumentException($"Тип оперативной памяти не был найден");
            foundedItem.Name = cpu.Name;
            foundedItem.Manufacturer = cpu.Manufacturer;
            foundedItem.Model = cpu.Model;
            foundedItem.SocketID = socket.ID;
            foundedItem.CountCoresID = countCores.ID;
            foundedItem.CountThreadsID = countThreads.ID;
            foundedItem.BaseFrequencyID = baseFrequency.ID;
            foundedItem.PriceID = price.ID;
            foundedItem.RAMTypeID = ramType.ID;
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
            return await db.FirstOrDefaultAsync(item => item.Name.ToLower() == name.ToLower()) ?? throw new Exception($"Не удалось найти объект {name}");
        }

    }
}
