using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.Models.Components.Motherboard;
using DiplomMagistrProject.Application.Services.Fuzzy;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.Motherboard
{
    public class MBCountSATASlotsService : IIntValueScoredService<MBCountSATASlotsEntity>
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly IFuzzyService<int> _fuzzyService;

        public MBCountSATASlotsService(UpgradePCApplicationContext context, IFuzzyService<int> fuzzyService)
        {
            _context = context;
            _fuzzyService = fuzzyService;
        }
        public async Task<MBCountSATASlotsEntity> Add(int value)
        {
            var score = new ScoredEntity();
            var addValue = new MBCountSATASlotsEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.MBCountSATASlots.Add(addValue);
            await _context.SaveChangesAsync();
            await Reassessment(value);
            return addValue;
        }

        public async Task<int?> GetMax()
        {
            return await _context.MBCountSATASlots.Select(c => c.Value).DefaultIfEmpty().MaxAsync();
        }

        public async Task<int?> GetMin()
        {
            return await _context.MBCountSATASlots.Select(c => c.Value).DefaultIfEmpty().MinAsync();
        }

        public async Task<MBCountSATASlotsEntity> GetOrAdd(int value)
        {
            var founded = await _context.MBCountSATASlots.FirstOrDefaultAsync(item => item.Value.Equals(value));
            if (founded != null) return founded;
            return await Add(value);
        }

        public async Task Reassessment(int value)
        {
            int max = (await GetMax()) ?? value;
            int min = (await GetMin()) ?? value;
            _fuzzyService.SetMaxMin(max, min);
            foreach (var item in _context.MBCountSATASlots)
            {
                item.SetScore(_fuzzyService.Fuzzify(item.Value));
            }
            await _context.SaveChangesAsync();
        }

        private bool SetMaxMinEdges(ref int max, ref int min, int value)
        {
            if (max < value)
            {
                max = value;
                return true;
            }
            else
            {
                if (min > value)
                {
                    min = value;
                    return true;
                }
            }
            return false;
        }
    }
}
