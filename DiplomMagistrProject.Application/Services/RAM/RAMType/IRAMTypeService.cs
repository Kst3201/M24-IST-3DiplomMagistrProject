namespace DiplomMagistrProject.Application.Services.RAM.RAMType
{
    public interface IRAMTypeService
    {
        Task<IEnumerable<RAMTypeDTO>> GetAll();
        Task<RAMTypeDTO> GetByID(int id);
        Task<RAMTypeDTO> GetByName(string name);
        Task<RAMTypeDTO> Add(RAMTypeDTO dto);
        Task<RAMTypeDTO> Update(RAMTypeDTO dto);
        Task Remove(int id);
        Task Remove(string name);
    }
}
