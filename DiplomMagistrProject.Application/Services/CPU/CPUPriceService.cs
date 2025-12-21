using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.Services.Fuzzy;
using DiplomMagistrProject.Application.Services.Fuzzy.FuzzifyFunctions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DiplomMagistrProject.Application.Services.CPU
{
    public class CPUPriceService : IDoubleValueScoredService<CPUPriceEntity>
    {
        private readonly UpgradePCApplicationContext _context;
        private readonly IFuzzyService<double> _fuzzyService;

        public CPUPriceService(UpgradePCApplicationContext context, IFuzzyService<double> fuzzyService)
        {
            _context = context;
            _fuzzyService = fuzzyService;
        }

        public async Task<CPUPriceEntity> Add(double value)
        {
            var score = new ScoredEntity();
            var addValue = new CPUPriceEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.CPUPrices.Add(addValue);
            await _context.SaveChangesAsync();
            await Reassessment(value);
            return addValue;
        }

        public async Task<double?> GetMax()
        {
            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM public.get_quantile(@table, @column, @percentile)";
            cmd.Parameters.Add(new NpgsqlParameter("table", "CPUPrices"));
            cmd.Parameters.Add(new NpgsqlParameter("column", "Value"));
            cmd.Parameters.Add(new NpgsqlParameter<double>("percentile", 0.75));
            var result = await cmd.ExecuteScalarAsync();
            await conn.CloseAsync();
            return Convert.ToDouble(result);
        }

        public async Task<double?> GetMin()
        {
            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM public.get_quantile(@table, @column, @percentile)";
            cmd.Parameters.Add(new NpgsqlParameter("table", "CPUPrices"));
            cmd.Parameters.Add(new NpgsqlParameter("column", "Value"));
            cmd.Parameters.Add(new NpgsqlParameter<double>("percentile", 0.1));
            var result = await cmd.ExecuteScalarAsync();
            await conn.CloseAsync();
            return Convert.ToDouble(result);
        }

        public async Task<CPUPriceEntity> GetOrAdd(double value)
        {
            var founded = await _context.CPUPrices.FirstOrDefaultAsync(item => item.Value.Equals(value));
            if (founded != null) return founded;
            return await Add(value);
        }

        public async Task Reassessment(double value)
        {
            double max = (await GetMax()) ?? value;
            double min = (await GetMin()) ?? value;
            _fuzzyService.SetMaxMin(max, min);
            foreach (var item in _context.CPUPrices)
            {
                item.SetScore(_fuzzyService.Fuzzify(item.Value, CriterianDirection.Descending));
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
