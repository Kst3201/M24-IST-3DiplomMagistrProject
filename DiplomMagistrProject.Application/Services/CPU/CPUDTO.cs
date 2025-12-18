namespace DiplomMagistrProject.Application.Services.CPU
{
    public class CPUDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public string SocketName { get; }
        public int CountCores { get; }
        public int CountThreads { get; }
        public int BaseFrequency { get; }
        public int RAMTypeID { get; }

        public CPUDTO(int iD, string name, string manufacturer, string model, string socketName, int countCores, int countThreads, int baseFrequency, int ramTypeID)
        {
            ID = iD;
            Name = name;
            Manufacturer = manufacturer;
            Model = model;
            SocketName = socketName;
            CountCores = countCores;
            CountThreads = countThreads;
            BaseFrequency = baseFrequency;
            RAMTypeID = ramTypeID;
        }
    }
}
