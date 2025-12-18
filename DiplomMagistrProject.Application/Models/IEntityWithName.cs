using System.ComponentModel.DataAnnotations.Schema;

namespace DiplomMagistrProject.Application.Models
{
    public interface IEntityWithName
    {
        string Name { get; set; }
    }
}
