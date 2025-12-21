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
            var score = new ScoredEntity();
            var addValue = new CPUThreadsCountiesEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.CPUThreadsCounties.Add(addValue);
            await _context.SaveChangesAsync();
            await Reassessment(value);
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

        public async Task Reassessment(int value)
        {
            int max = (await GetMax()) ?? value;
            int min = (await GetMin()) ?? value;
            _fuzzifyService.SetMaxMin(max, min);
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
