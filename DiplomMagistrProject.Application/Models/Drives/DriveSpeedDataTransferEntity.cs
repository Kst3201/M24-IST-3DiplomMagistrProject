namespace DiplomMagistrProject.Application.Models.Components.Drives
{
    public class DriveSpeedDataTransferEntity : IntValueScoredEntity
    {
        public int ID { get; set; }

        public List<DriveEntity> Drives { get; set; } = [];
    }
}
