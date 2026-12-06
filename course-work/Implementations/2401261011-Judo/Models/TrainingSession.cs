
using System.ComponentModel.DataAnnotations;

namespace FitnessManagementSystem.Models
{
    public class TrainingSession
    {
        [Key]
        public int SessionId { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(100, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Дата на тренировка")]
        public DateTime TrainingDate { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Range(15, 300, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Продължителност (мин.)")]
        public int DurationMinutes { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(50, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Вид тренировка")]
        public string TrainingType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Range(1, 100, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Максимален брой участници")]
        public int MaxParticipants { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Треньор")]
        public int CoachId { get; set; }

        [StringLength(300, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        // Navigation property
        [Display(Name = "Треньор")]
        public Coach? Coach { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Отменена")]
        public bool IsCancelled { get; set; }
    }
}
