using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.RAMs;
using DiplomMagistrProject.Application.Services.Fuzzy;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.RAM
{
    public class RAMSingleModuleCapacityService : IIntValueScoredService<RAMSingleModuleCapacityEntity>
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly IFuzzyService _fuzzyService;

        public RAMSingleModuleCapacityService(UpgradePCApplicationContext context, IFuzzyService fuzzyService)
        {
            _context = context;
            _fuzzyService = fuzzyService;
        }

        public async Task<RAMSingleModuleCapacityEntity> Add(int value)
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
            var addValue = new RAMSingleModuleCapacityEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.RAMSingleModuleCapacities.Add(addValue);
            await _context.SaveChangesAsync();
            return addValue;
        }

        public async Task<int?> GetMax()
        {
            return await _context.RAMSingleModuleCapacities.MaxAsync(c => c.Value);
        }

        public async Task<int?> GetMin()
        {
            return await _context.RAMSingleModuleCapacities.MinAsync(c => c.Value);
        }

        public async Task<RAMSingleModuleCapacityEntity> GetOrAdd(int value)
        {
            var founded = await _context.RAMSingleModuleCapacities.FirstOrDefaultAsync(item => item.Equals(value));
            if (founded != null) return founded;
            return await Add(value);
        }

        public async Task Reassessment(int max, int min)
        {
            foreach (var item in _context.RAMSingleModuleCapacities)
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
