using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.VideoCards.GPUs;
using DiplomMagistrProject.Application.Services.Fuzzy;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.VideoCard.GPU
{
    public class GPUCountRasterizationBlocksService : IIntValueScoredService<GPUCountRasterizationBlocksEntity>
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly IFuzzyService<int> _fuzzyService;

        public GPUCountRasterizationBlocksService(UpgradePCApplicationContext context, IFuzzyService<int> fuzzyService)
        {
            _context = context;
            _fuzzyService = fuzzyService;
        }

        public async Task<GPUCountRasterizationBlocksEntity> Add(int value)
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
            var addValue = new GPUCountRasterizationBlocksEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.GPURasterizationBlocksCounties.Add(addValue);
            await _context.SaveChangesAsync();
            return addValue;
        }

        public async Task<int?> GetMax()
        {
            return await _context.GPURasterizationBlocksCounties.Select(c => c.Value).DefaultIfEmpty().MaxAsync();
        }

        public async Task<int?> GetMin()
        {
            return await _context.GPURasterizationBlocksCounties.Select(c => c.Value).DefaultIfEmpty().MinAsync();
        }

        public async Task<GPUCountRasterizationBlocksEntity> GetOrAdd(int value)
        {
            var founded = await _context.GPURasterizationBlocksCounties.FirstOrDefaultAsync(item => item.Value.Equals(value));
            if (founded != null) return founded;
            return await Add(value);
        }

        public async Task Reassessment(int max, int min)
        {
            foreach (var item in _context.GPURasterizationBlocksCounties)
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
