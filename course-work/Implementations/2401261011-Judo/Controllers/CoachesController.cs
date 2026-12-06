using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FitnessManagementSystem.Data;
using FitnessManagementSystem.Models;

namespace FitnessManagementSystem.Controllers
{
    public class CoachesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoachesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Coaches
        public async Task<IActionResult> Index(string? firstName, string? lastName,
            string? email, int? minExperience, string? sortOrder, int page = 1)
        {
            const int pageSize = 3;
            var query = _context.Coaches.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(firstName))
                query = query.Where(c => c.FirstName.Contains(firstName.Trim()));
            if (!string.IsNullOrWhiteSpace(lastName))
                query = query.Where(c => c.LastName.Contains(lastName.Trim()));
            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(c => c.Email.Contains(email.Trim()));
            if (minExperience.HasValue)
                query = query.Where(c => c.ExperienceYears >= minExperience.Value);

            var ordered = sortOrder switch
            {
                "first_desc" => query.OrderByDescending(c => c.FirstName),
                "last" => query.OrderBy(c => c.LastName),
                "last_desc" => query.OrderByDescending(c => c.LastName),
                "experience" => query.OrderBy(c => c.ExperienceYears),
                "experience_desc" => query.OrderByDescending(c => c.ExperienceYears),
                "salary" => query.OrderBy(c => c.Salary),
                "salary_desc" => query.OrderByDescending(c => c.Salary),
                "date" => query.OrderBy(c => c.HireDate),
                "date_desc" => query.OrderByDescending(c => c.HireDate),
                _ => query.OrderBy(c => c.FirstName)
            };

            int totalCount = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            page = Math.Clamp(page, 1, totalPages);

            ViewData["FirstName"] = firstName;
            ViewData["LastName"] = lastName;
            ViewData["Email"] = email;
            ViewData["MinExperience"] = minExperience;
            ViewData["SortOrder"] = sortOrder ?? "first";
            ViewData["TotalCount"] = totalCount;
            ViewData["TotalPages"] = totalPages;
            ViewData["CurrentPage"] = page;

            return View(await ordered.ThenBy(c => c.CoachId)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync());
        }

        // GET: Coaches/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coach = await _context.Coaches
                .FirstOrDefaultAsync(m => m.CoachId == id);
            if (coach == null)
            {
                return NotFound();
            }

            return View(coach);
        }

        // GET: Coaches/Create
        [Authorize(Roles = "User,Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Coaches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Create([Bind("CoachId,FirstName,LastName,Email,Phone,ExperienceYears,Salary,HireDate")] Coach coach)
        {
            if (ModelState.IsValid)
            {
                _context.Add(coach);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(coach);
        }

        // GET: Coaches/Edit/5
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coach = await _context.Coaches.FindAsync(id);
            if (coach == null)
            {
                return NotFound();
            }
            return View(coach);
        }

        // POST: Coaches/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("CoachId,FirstName,LastName,Email,Phone,ExperienceYears,Salary,HireDate")] Coach coach)
        {
            if (id != coach.CoachId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(coach);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CoachExists(coach.CoachId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(coach);
        }

        // GET: Coaches/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var coach = await _context.Coaches
                .FirstOrDefaultAsync(m => m.CoachId == id);
            if (coach == null)
            {
                return NotFound();
            }

            return View(coach);
        }

        // POST: Coaches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var coach = await _context.Coaches.FindAsync(id);
            if (coach != null)
            {
                _context.Coaches.Remove(coach);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Number == 547)
            {
                return View("~/Views/Shared/DeleteBlocked.cshtml", (object)"Този треньор има свързани тренировки. Първо променете треньора на тези тренировки.");
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CoachExists(int id)
        {
            return _context.Coaches.Any(e => e.CoachId == id);
        }
    }
}
