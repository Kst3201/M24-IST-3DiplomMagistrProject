using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.Services.Fuzzy;
using DiplomMagistrProject.Application.Services.Fuzzy.FuzzifyFunctions;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.CPU
{
    public class CPUThreadsCountiesService : IIntValueScoredService<CPUThreadsCountiesEntity>
    {
        private UpgradePCApplicationContext _context;
        private IFuzzyService<int> _fuzzifyService;
        public CPUThreadsCountiesService(UpgradePCApplicationContext context, IFuzzyService<int> function)
        {
            _context = context;
            _fuzzifyService = function;
        }

        public async Task<CPUThreadsCountiesEntity> Add(int value)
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
            _fuzzifyService.SetMaxMin(maxValue, minValue);
            if (isChangedEdges)
            {
                await Reassessment(maxValue, minValue);
            }
            ScoredEntity score = _fuzzifyService.Fuzzify(value);
            CPUThreadsCountiesEntity addValue = new CPUThreadsCountiesEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.CPUThreadsCounties.Add(addValue);
            await _context.SaveChangesAsync();
            return addValue;
        }

        public async Task<int?> GetMax()
        {
            return  await _context.CPUThreadsCounties.Select(c => c.Value).DefaultIfEmpty().MaxAsync();
        }

        public async Task<int?> GetMin()
        {
            return await _context.CPUThreadsCounties.Select(c => c.Value).DefaultIfEmpty().MinAsync();
        }

        public async Task<CPUThreadsCountiesEntity> GetOrAdd(int value)
        {
            var founded = await _context.CPUThreadsCounties.FirstOrDefaultAsync(item => item.Value.Equals(value));
            if (founded != null) return founded;
            return await Add(value);
        }

        public async Task Reassessment(int max, int min)
        {
            foreach (var item in _context.CPUThreadsCounties)
            {
                item.SetScore(_fuzzifyService.Fuzzify(item.Value));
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
