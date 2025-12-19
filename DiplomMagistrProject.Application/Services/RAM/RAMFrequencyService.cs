using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.RAMs;
using DiplomMagistrProject.Application.Services.Fuzzy;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.RAM
{
    public class RAMFrequencyService : IIntValueScoredService<RAMFrequencyEntity>
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly IFuzzyService<int> _fuzzyService;

        public RAMFrequencyService(UpgradePCApplicationContext context, IFuzzyService<int> fuzzyService)
        {
            _context = context;
            _fuzzyService = fuzzyService;
        }

        public async Task<RAMFrequencyEntity> Add(int value)
        {
            int? max = await GetMax();
            int? min = await GetMin();
            if (!max.HasValue)
            {
                max = value;
                min = value;
            }
            int maxValue = max.Value;
            int minValue = min.Value;
            bool isChangedEdges = SetMaxMinEdges(ref maxValue, ref minValue, value);
            _fuzzyService.SetMaxMin(maxValue, minValue);
            if (isChangedEdges)
            {
                await Reassessment(maxValue, minValue);
            }
            ScoredEntity score = _fuzzyService.Fuzzify(value);
            var addValue = new RAMFrequencyEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.RAMFrequencies.Add(addValue);
            await _context.SaveChangesAsync();
            return addValue;
        }

        public async Task<int?> GetMax()
        {
            return await _context.RAMFrequencies.Select(c => c.Value).DefaultIfEmpty().MaxAsync();
        }

        public async Task<int?> GetMin()
        {
            return await _context.RAMFrequencies.Select(c => c.Value).DefaultIfEmpty().MinAsync();
        }

        public async Task<RAMFrequencyEntity> GetOrAdd(int value)
        {
            var founded = await _context.RAMFrequencies.FirstOrDefaultAsync(item => item.Value.Equals(value));
            if (founded != null) return founded;
            return await Add(value);
        }

        public async Task Reassessment(int max, int min)
        {
            foreach (var item in _context.RAMFrequencies)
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
