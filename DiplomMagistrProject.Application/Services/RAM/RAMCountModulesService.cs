using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Drives;
using DiplomMagistrProject.Application.Models.RAMs;
using DiplomMagistrProject.Application.Services.Fuzzy;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.RAM
{
    public class RAMCountModulesService : IIntValueScoredService<RAMCountModulesEntity>
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly IFuzzyService _fuzzyService;

        public RAMCountModulesService(UpgradePCApplicationContext context, IFuzzyService fuzzyService)
        {
            _context = context;
            _fuzzyService = fuzzyService;
        }

        public async Task<RAMCountModulesEntity> Add(int value)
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
            var addValue = new RAMCountModulesEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.RAMModulesCounties.Add(addValue);
            await _context.SaveChangesAsync();
            return addValue;
        }

        public async Task<int?> GetMax()
        {
            return await _context.RAMModulesCounties.MaxAsync(c => c.Value);
        }

        public async Task<int?> GetMin()
        {
            return await _context.RAMModulesCounties.MinAsync(c => c.Value);
        }

        public async Task<RAMCountModulesEntity> GetOrAdd(int value)
        {
            var founded = await _context.RAMModulesCounties.FirstOrDefaultAsync(item => item.Equals(value));
            if (founded != null) return founded;
            return await Add(value);
        }

        public async Task Reassessment(int max, int min)
        {
            foreach (var item in _context.RAMModulesCounties)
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
