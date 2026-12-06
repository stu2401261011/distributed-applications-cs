using System.ComponentModel.DataAnnotations;
using FitnessManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessManagementSystem.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly UserManager<IdentityUser> _users;
    private readonly SignInManager<IdentityUser> _signIn;
    private readonly ApplicationDbContext _context;

    public RegisterModel(UserManager<IdentityUser> users,
        SignInManager<IdentityUser> signIn, ApplicationDbContext context)
    {
        _users = users;
        _signIn = signIn;
        _context = context;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();
    public string ReturnUrl { get; set; } = "/";

    public class InputModel
    {
        [Display(Name = "Имейл")]
        [Required(ErrorMessage = "Имейлът е задължителен."), EmailAddress(ErrorMessage = "Въведете валиден имейл."), StringLength(256, ErrorMessage = "Максимум 256 символа.")]
        public string Email { get; set; } = "";
        [Required(ErrorMessage = "Паролата е задължителна."), StringLength(100, MinimumLength = 6, ErrorMessage = "Паролата трябва да съдържа между {2} и {1} символа."), DataType(DataType.Password)]
        [Display(Name = "Парола")]
        public string Password { get; set; } = "";
        [Required(ErrorMessage = "Потвърдете паролата."), DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат.")]
        [Display(Name = "Потвърди паролата")]
        public string ConfirmPassword { get; set; } = "";
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl! : Url.Content("~/");
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        OnGet(returnUrl);
        if (!ModelState.IsValid) return Page();

        await using var transaction = await _context.Database.BeginTransactionAsync();
        var user = new IdentityUser { UserName = Input.Email, Email = Input.Email };
        var result = await _users.CreateAsync(user, Input.Password);
        if (result.Succeeded)
            result = await _users.AddToRoleAsync(user, "User");

        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        await transaction.CommitAsync();
        await _signIn.SignInAsync(user, isPersistent: false);
        return LocalRedirect(ReturnUrl);
    }
}
