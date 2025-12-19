using DiplomMagistrProject.Application.Services.RAM.RAMType;
using System.ComponentModel.DataAnnotations;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes
{
    public class RAMTypeViewModel
    {
        public int ID { get; }
        [Required(ErrorMessage = "Название обязательно")]
        [Display(Name = "Название")]
        [StringLength(50, ErrorMessage = "Название не должно превышать 50 символов")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Оценка 1 обязательна")]
        [Display(Name = "Оценка 1")]
        [Range(0, 100, ErrorMessage = "Оценка должна быть от 0 до 100")]
        public double ScoreOne { get; set; } = 0;

        [Required(ErrorMessage = "Оценка 2 обязательна")]
        [Display(Name = "Оценка 2")]
        [Range(0, 100, ErrorMessage = "Оценка должна быть от 0 до 100")]
        public double ScoreTwo { get; set; } = 0;

        [Required(ErrorMessage = "Оценка 3 обязательна")]
        [Display(Name = "Оценка 3")]
        [Range(0, 100, ErrorMessage = "Оценка должна быть от 0 до 100")]
        public double ScoreThree { get; set; } = 0;

        [Required(ErrorMessage = "Оценка 4 обязательна")]
        [Display(Name = "Оценка 4")]
        [Range(0, 100, ErrorMessage = "Оценка должна быть от 0 до 100")]
        public double ScoreFour { get; set; } = 0;

        [Required(ErrorMessage = "Оценка 5 обязательна")]
        [Display(Name = "Оценка 5")]
        [Range(0, 100, ErrorMessage = "Оценка должна быть от 0 до 100")]
        public double ScoreFive { get; set; } = 0;

        public RAMTypeViewModel()
        {

        }

        public RAMTypeViewModel(RAMTypeDTO dto)
        {
            ID = dto.ID;
            Name = dto.Name;
            ScoreOne = dto.ScoreOne;
            ScoreTwo = dto.ScoreTwo;
            ScoreThree = dto.ScoreThree;
            ScoreFour = dto.ScoreFour;
            ScoreFive = dto.ScoreFive;
        }
    }
}
