
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessManagementSystem.Models
{
    public class Coach
    {
        [Key]
        public int CoachId { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(50, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Име")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(50, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; } = string.Empty;

        [NotMapped]
        [Display(Name = "Пълно име")]
        public string FullName => FirstName + " " + LastName;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [EmailAddress(ErrorMessage = "Въведете валиден имейл.")]
        [StringLength(100, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Имейл")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Phone(ErrorMessage = "Въведете валиден телефон.")]
        [StringLength(20, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
        [Display(Name = "Телефон")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Range(0, 60, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Опит (години)")]
        public int ExperienceYears { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 100000, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
        [Display(Name = "Заплата")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [Display(Name = "Дата на назначаване")]
        public DateTime HireDate { get; set; }

        // Navigation property
        public ICollection<TrainingSession> TrainingSessions { get; set; }
            = new List<TrainingSession>();
    }
}
