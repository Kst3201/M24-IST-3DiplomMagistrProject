using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.RAMs;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.RAM;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace DiplomMagistrProject.Application.Services.RAM
{
    public class RAMTypeService
    {
        private readonly UpgradePCApplicationContext _context;

        public RAMTypeService(UpgradePCApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RAMTypeEntity>> GetAll()
        {
            return await _context.RAMTypes
                .ToListAsync();
        }

        public async Task<RAMTypeEntity?> GetByID(int id)
        {
            return await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID == id);
        }

        public async Task<RAMTypeEntity?> GetByName(string name)
        {
            return await _context.RAMTypes.FirstOrDefaultAsync(item => item.Name == name);
        }

        public async Task<RAMTypeEntity> Add(RAMTypeDTO dto)
        {
            var foundedItem = await GetByName(dto.Name);
            if (foundedItem != null) throw new ArgumentException($"Тип оперативной памяти {dto.Name} уже существует");
            RAMTypeEntity newValue = new RAMTypeEntity()
            {
                Name = dto.Name,
                ScoreOne = dto.ScoreOne,
                ScoreTwo = dto.ScoreTwo,
                ScoreThree = dto.ScoreThree,
                ScoreFour = dto.ScoreFour,
                ScoreFive = dto.ScoreFive
            };
            await _context.RAMTypes.AddAsync(newValue);
            await _context.SaveChangesAsync();
            return newValue;
        }

        public async Task Remove(int id)
        {
            var foundedItem = await GetByID(id);
            if (foundedItem == null) throw new ArgumentException($"Тип оперативной памяти c ID {id} не найден");
            _context.Remove(foundedItem);
            await _context.SaveChangesAsync();
        }

        public async Task Remove(string name)
        {
            var foundedItem = await GetByName(name);
            if (foundedItem == null) throw new ArgumentException($"Тип оперативной памяти {name} не найден");
            _context.Remove(foundedItem);
            await _context.SaveChangesAsync();
        }

        public async Task<RAMTypeEntity> Update(RAMTypeDTO dto)
        {
            var foundedItem = await GetByID(dto.ID);
            if (foundedItem == null) throw new ArgumentException($"Тип оперативной памяти {dto.Name} не найден");
            foundedItem.Name = dto.Name;
            foundedItem.ScoreOne = dto.ScoreOne;
            foundedItem.ScoreTwo = dto.ScoreTwo;
            foundedItem.ScoreThree = dto.ScoreThree;
            foundedItem.ScoreFour = dto.ScoreFour;
            foundedItem.ScoreFive = dto.ScoreFive;
            await _context.SaveChangesAsync();
            return foundedItem;
        }
    }
}
