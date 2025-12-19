namespace DiplomMagistrProject.Application.Models.Components.Drives
{
    public class DrivePriceEntity : DoubleValueScoredEntity
    {
        public int ID { get; set; }
        public List<DriveEntity> Drives { get; set; } = new();
    }
}
