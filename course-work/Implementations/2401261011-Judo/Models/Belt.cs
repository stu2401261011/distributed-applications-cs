
using System.ComponentModel.DataAnnotations;

namespace FitnessManagementSystem.Models
{
    public class Belt
    {
        [Key]
        public int BeltId { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(30, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Цвят")]
        public string Color { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Range(1, 20, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Ранг")]
        public int Rank { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Range(4, 100, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Минимална възраст")]
        public int MinimumAge { get; set; }

        [StringLength(200, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Display(Name = "За напреднали")]
        public bool IsAdvanced { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Дата на създаване")]
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public ICollection<Athlete> Athletes { get; set; }
            = new List<Athlete>();
    }
}
