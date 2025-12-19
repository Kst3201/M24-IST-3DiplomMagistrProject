using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.Models.Components.Drives;
using DiplomMagistrProject.Application.Services.Fuzzy;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Services.Drive
{
    public class DrivePriceService : IDoubleValueScoredService<DrivePriceEntity>
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly IFuzzyService<double> _fuzzyService;

        public DrivePriceService(UpgradePCApplicationContext context, IFuzzyService<double> fuzzyService)
        {
            _context = context;
            _fuzzyService = fuzzyService;
        }

        public async Task<DrivePriceEntity> Add(double value)
        {
            double? max = await GetMax();
            double? min = await GetMin();
            if (!max.HasValue)
            {
                max = value;
                min = value;
            }
            double maxValue = max.Value;
            double minValue = min.Value;
            bool isChangedEdges = SetMaxMinEdges(ref maxValue, ref minValue, value);
            _fuzzyService.SetMaxMin(maxValue, minValue);
            if (isChangedEdges)
            {
                await Reassessment(maxValue, minValue);
            }
            ScoredEntity score = _fuzzyService.Fuzzify(value);
            var addValue = new DrivePriceEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.DrivePrices.Add(addValue);
            await _context.SaveChangesAsync();
            return addValue;
        }

        public async Task<double?> GetMax()
        {
            return await _context.DrivePrices.Select(c => c.Value).DefaultIfEmpty().MaxAsync();
        }

        public async Task<double?> GetMin()
        {
            return await _context.DrivePrices.Select(c => c.Value).DefaultIfEmpty().MinAsync();
        }

        public async Task<DrivePriceEntity> GetOrAdd(double value)
        {
            var founded = await _context.DrivePrices.FirstOrDefaultAsync(item => item.Value.Equals(value));
            if (founded != null) return founded;
            return await Add(value);
        }

        public async Task Reassessment(double max, double min)
        {
            foreach (var item in _context.DrivePrices)
            {
                item.SetScore(_fuzzyService.Fuzzify(item.Value));
            }
            await _context.SaveChangesAsync();
        }

        private bool SetMaxMinEdges(ref double max, ref double min, double value)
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
