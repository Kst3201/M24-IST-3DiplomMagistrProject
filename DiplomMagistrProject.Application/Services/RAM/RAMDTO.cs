namespace DiplomMagistrProject.Application.Services.RAM
{
    public class RAMDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public int RAMTypeID { get; }
        public int SingleModuleCapacity { get; }
        public int CountModules { get; }
        public int Frequency { get; }

        public RAMDTO(int id, string name, string manufacturer, string model, int ramTypeID, int singleModuleCapacity, int countModules, int frequency)
        {
            ID = id;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            RAMTypeID = ramTypeID;
            SingleModuleCapacity = singleModuleCapacity;
            CountModules = countModules;
            Frequency = frequency;
        }
    }
}
