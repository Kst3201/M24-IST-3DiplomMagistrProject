namespace DiplomMagistrProject.Application.Models
{
    public interface IComponentEntity : IEntityWithName
    {
        public string Manufacturer { get; set; }
        public string Model { get; set; }
    }
}
