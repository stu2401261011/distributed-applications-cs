
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessManagementSystem.Models
{
	public class Athlete
	{
        [Key]
        public int AthleteId { get; set; }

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
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}",
            ApplyFormatInEditMode = true)]
        [Display(Name = "Дата на раждане")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
		[StringLength(10, ErrorMessage = "Полето {0} допуска най-много {1} символа.")]
		[Display(Name = "Пол")]
		public string Gender { get; set; } = string.Empty;

		[Required(ErrorMessage = "Полето {0} е задължително.")]
		[Column(TypeName = "decimal(5,2)")]
		[Range(20, 300, ErrorMessage = "Полето {0} трябва да е между {1} и {2}.")]
		[Display(Name = "Тегло (кг)")]
		public decimal Weight { get; set; }

		[Required(ErrorMessage = "Полето {0} е задължително.")]
		[Display(Name = "Дата на регистрация")]
		public DateTime RegistrationDate { get; set; }

		[Required(ErrorMessage = "Полето {0} е задължително.")]
		[Display(Name = "Колан")]
		public int BeltId { get; set; }

		[Display(Name = "Активен")]
		public bool IsActive { get; set; } = true;

		// Navigation property
		[Display(Name = "Колан")]
		public Belt? Belt { get; set; }
	}
}
