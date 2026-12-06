using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessManagementSystem.Models
{
    public class CompetitionResult
    {
        [Key]
        public int ResultId { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Състезател")]
        public int AthleteId { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Състезание")]
        public int CompetitionId { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Range(1, 100, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Класиране")]
        public int Place { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Range(0, 100, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Победи")]
        public int Wins { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Range(0, 100, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Загуби")]
        public int Losses { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Column(TypeName = "decimal(8,2)")]
        [Range(0, 10000, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Точки")]
        public decimal Points { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(20, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Медал")]
        public string Medal { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Дата на записване")]
        public DateTime RecordedAt { get; set; }

        // Navigation properties
        [Display(Name = "Състезател")]
        public Athlete? Athlete { get; set; }

        [Display(Name = "Състезание")]
        public Competition? Competition { get; set; }
    }
}
