namespace DiplomMagistrProject.Application.Services.Motherboard
{
    public class MotherboardDTO
    {
        public int ID { get; }
        public string Name { get; }
        public string Manufacturer { get; }
        public string Model { get; }
        public string Size { get; }
        public string Socket { get; }
        public int RAMTypeID { get; }
        public int RAMCountSlots { get; }
        public int MaxRAMValue { get; }
        public int MaxRAMFrequency { get; }
        public string PCIEInterface { get; }
        public int CountPCIEX16Slots { get; }
        public int CountM2Slots { get; }
        public int CountSATASlots { get; }
    }
}
