using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessManagementSystem.Controllers;

[AllowAnonymous]
public class GalleryController : Controller
{
    public IActionResult Index() => View();
}
