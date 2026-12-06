using System.ComponentModel.DataAnnotations;
namespace FitnessManagementSystem.Models;
public class UserRoleViewModel
{
    public string Id { get; set; } = "";
    [Display(Name = "Имейл")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Полето {0} е задължително.")]
    [Display(Name = "Роля")]
    public string Role { get; set; } = "User";
    public bool IsCurrentUser { get; set; }
}
