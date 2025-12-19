using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DiplomMagistrProject.Application.Models
{
    [NotMapped]
    public class DoubleValueScoredEntity : ScoredEntity
    {
        [Required]
        public double Value { get; set; } = 0;
    }
}
