using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes
{
    public class RAMTypeInfoViewModel
    {
        public int ID { get; }
        public string Name { get; } = string.Empty;

        public RAMTypeInfoViewModel(int id, string name)
        {
            ID = id;
            Name = name;
        }
    }
}
