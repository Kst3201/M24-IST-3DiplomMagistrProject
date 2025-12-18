namespace DiplomMagistrProject.Application.Services.Drive
{
    public class DriveDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public int Capacity { get; }
        public int SpeedData { get; }
        public string ConnectionInterface { get; }

        public DriveDTO(int id, string name, string manufacturer, string model, int capacity, int speedData, string connectionInterface)
        {
            ID = id;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            Capacity = capacity;
            SpeedData = speedData;
            ConnectionInterface = connectionInterface;
        }
    }
}
