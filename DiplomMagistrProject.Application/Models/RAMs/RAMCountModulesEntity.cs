
namespace DiplomMagistrProject.Application.Models.RAMs
{
    public class RAMCountModulesEntity : IntValueScoredEntity
    {
        public int ID { get; set; }

        public List<RAMEntity> RAMs { get; set; } = [];
    }
}
