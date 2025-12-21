using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.Models.Components.Drives;
using DiplomMagistrProject.Application.Services.Fuzzy;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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
            var score = new ScoredEntity();
            var addValue = new DrivePriceEntity()
            {
                Value = value,
            };
            addValue.SetScore(score);
            _context.DrivePrices.Add(addValue);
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
            cmd.Parameters.Add(new NpgsqlParameter("table", "DrivePrices"));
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
            cmd.Parameters.Add(new NpgsqlParameter("table", "DrivePrices"));
            cmd.Parameters.Add(new NpgsqlParameter("column", "Value"));
            cmd.Parameters.Add(new NpgsqlParameter<double>("percentile", 0.1));
            var result = await cmd.ExecuteScalarAsync();
            await conn.CloseAsync();
            return Convert.ToDouble(result);
        }

        public async Task<DrivePriceEntity> GetOrAdd(double value)
        {
            var founded = await _context.DrivePrices.FirstOrDefaultAsync(item => item.Value.Equals(value));
            if (founded != null) return founded;
            return await Add(value);
        }

        public async Task Reassessment(double value)
        {
            double max = (await GetMax()) ?? value;
            double min = (await GetMin()) ?? value;
            _fuzzyService.SetMaxMin(max, min);
            foreach (var item in _context.DrivePrices)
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
