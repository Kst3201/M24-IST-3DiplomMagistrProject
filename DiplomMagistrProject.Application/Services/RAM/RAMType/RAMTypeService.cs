using DiplomMagistrProject.Application.Data;
using DiplomMagistrProject.Application.Models;
using DiplomMagistrProject.Application.Models.Components.RAMs;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace DiplomMagistrProject.Application.Services.RAM.RAMType
{
    public class RAMTypeService : IRAMTypeService
    {
        private readonly UpgradePCApplicationContext _context;

        public RAMTypeService(UpgradePCApplicationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RAMTypeDTO>> GetAll()
        {
            var list =  await _context.RAMTypes
                .ToListAsync();
            var result = new List<RAMTypeDTO>();
            foreach (var type in list)
            {
                result.Add(new RAMTypeDTO(type.ID, type.Name, type.ScoreOne, type.ScoreTwo, type.ScoreThree, type.ScoreFour, type.ScoreFive));
            }
            return result;
        }

        public async Task<RAMTypeDTO> GetByID(int id)
        {
            var founded = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID == id);
            if (founded == null)
                return null;
            return new RAMTypeDTO(founded.ID, founded.Name, founded.ScoreOne, founded.ScoreTwo, founded.ScoreThree, founded.ScoreFour, founded.ScoreFive);
        }

        public async Task<RAMTypeDTO> GetByName(string name)
        {
            var founded = await _context.RAMTypes.FirstOrDefaultAsync(item => item.Name == name);
            if (founded == null)
                return null;
            return new RAMTypeDTO(founded.ID, founded.Name, founded.ScoreOne, founded.ScoreTwo, founded.ScoreThree, founded.ScoreFour, founded.ScoreFive);
        }

        public async Task<RAMTypeDTO> Add(RAMTypeDTO dto)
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
            return new RAMTypeDTO(newValue.ID, newValue.Name, newValue.ScoreOne, newValue.ScoreTwo, newValue.ScoreThree, newValue.ScoreFour, newValue.ScoreFive);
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

        public async Task<RAMTypeDTO> Update(RAMTypeDTO dto)
        {
            var founded = await _context.RAMTypes.FirstOrDefaultAsync(item => item.ID == dto.ID);
            if (founded == null)
                throw new Exception($"Не удалось обновить. Тип оперативной памяти не найден");
            if (founded == null) throw new ArgumentException($"Тип оперативной памяти {dto.Name} не найден");
            founded.Name = dto.Name;
            founded.ScoreOne = dto.ScoreOne;
            founded.ScoreTwo = dto.ScoreTwo;
            founded.ScoreThree = dto.ScoreThree;
            founded.ScoreFour = dto.ScoreFour;
            founded.ScoreFive = dto.ScoreFive;
            await _context.SaveChangesAsync();
            return new RAMTypeDTO(founded.ID, founded.Name, founded.ScoreOne, founded.ScoreTwo, founded.ScoreThree, founded.ScoreFour, founded.ScoreFive);
        }
    }
}
