
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessManagementSystem.Models
{
    public class Competition
    {
        [Key]
        public int CompetitionId { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(100, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Име")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(100, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Място")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Дата на състезанието")]
        public DateTime CompetitionDate { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(50, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Категория")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Column(TypeName = "decimal(8,2)")]
        [Range(0, 100000, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Такса за участие")]
        public decimal EntryFee { get; set; }

        [Display(Name = "Приключило")]
        public bool IsCompleted { get; set; }

        [StringLength(300, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        // Navigation property
        public ICollection<CompetitionResult> Results { get; set; }
            = new List<CompetitionResult>();
    }
}
