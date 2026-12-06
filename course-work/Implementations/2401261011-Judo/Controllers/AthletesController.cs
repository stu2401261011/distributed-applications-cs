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
    public class AthletesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AthletesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Athletes
        public async Task<IActionResult> Index(string? firstName, string? lastName,
            int? beltId, string? gender, bool? isActive, string? sortOrder, int page = 1)
        {
            const int pageSize = 3;
            var query = _context.Athletes.Include(a => a.Belt).AsNoTracking();

            if (!string.IsNullOrWhiteSpace(firstName))
                query = query.Where(a => a.FirstName.Contains(firstName.Trim()));
            if (!string.IsNullOrWhiteSpace(lastName))
                query = query.Where(a => a.LastName.Contains(lastName.Trim()));
            if (beltId.HasValue)
                query = query.Where(a => a.BeltId == beltId.Value);
            if (!string.IsNullOrWhiteSpace(gender))
                query = query.Where(a => a.Gender == gender);
            if (isActive.HasValue)
                query = query.Where(a => a.IsActive == isActive.Value);

            var ordered = sortOrder switch
            {
                "name_desc" => query.OrderByDescending(a => a.FirstName),
                "last" => query.OrderBy(a => a.LastName),
                "last_desc" => query.OrderByDescending(a => a.LastName),
                "weight" => query.OrderBy(a => a.Weight),
                "weight_desc" => query.OrderByDescending(a => a.Weight),
                "birth" => query.OrderBy(a => a.DateOfBirth),
                "birth_desc" => query.OrderByDescending(a => a.DateOfBirth),
                _ => query.OrderBy(a => a.FirstName)
            };

            int totalCount = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            page = Math.Clamp(page, 1, totalPages);

            ViewData["FirstName"] = firstName;
            ViewData["LastName"] = lastName;
            ViewData["BeltId"] = beltId;
            ViewData["Gender"] = gender;
            ViewData["IsActive"] = isActive;
            ViewData["SortOrder"] = sortOrder;
            ViewData["Page"] = page;
            ViewData["TotalPages"] = totalPages;
            ViewData["TotalCount"] = totalCount;
            ViewData["Belts"] = new SelectList(await _context.Belts.AsNoTracking()
                .OrderBy(b => b.Color).ToListAsync(), "BeltId", "Color", beltId);

            return View(await ordered.ThenBy(a => a.AthleteId)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync());
        }

        // GET: Athletes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var athlete = await _context.Athletes
                .Include(a => a.Belt)
                .FirstOrDefaultAsync(m => m.AthleteId == id);
            if (athlete == null)
            {
                return NotFound();
            }

            return View(athlete);
        }

        // GET: Athletes/Create
        [Authorize(Roles = "User,Admin")]
        public IActionResult Create()
        {
            ViewData["BeltId"] = new SelectList(_context.Belts, "BeltId", "Color");
            return View();
        }

        // POST: Athletes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Create([Bind("AthleteId,FirstName,LastName,DateOfBirth,Gender,Weight,RegistrationDate,BeltId,IsActive")] Athlete athlete)
        {
            if (ModelState.IsValid)
            {
                _context.Add(athlete);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BeltId"] = new SelectList(_context.Belts, "BeltId", "Color", athlete.BeltId);
            return View(athlete);
        }

        // GET: Athletes/Edit/5
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var athlete = await _context.Athletes.FindAsync(id);
            if (athlete == null)
            {
                return NotFound();
            }
            ViewData["BeltId"] = new SelectList(_context.Belts, "BeltId", "Color", athlete.BeltId);
            return View(athlete);
        }

        // POST: Athletes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("AthleteId,FirstName,LastName,DateOfBirth,Gender,Weight,RegistrationDate,BeltId,IsActive")] Athlete athlete)
        {
            if (id != athlete.AthleteId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(athlete);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AthleteExists(athlete.AthleteId))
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
            ViewData["BeltId"] = new SelectList(_context.Belts, "BeltId", "Color", athlete.BeltId);
            return View(athlete);
        }

        // GET: Athletes/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var athlete = await _context.Athletes
                .Include(a => a.Belt)
                .FirstOrDefaultAsync(m => m.AthleteId == id);
            if (athlete == null)
            {
                return NotFound();
            }

            return View(athlete);
        }

        // POST: Athletes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var athlete = await _context.Athletes.FindAsync(id);
            if (athlete != null)
            {
                _context.Athletes.Remove(athlete);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Number == 547)
            {
                return View("~/Views/Shared/DeleteBlocked.cshtml", (object)"Този състезател има свързани резултати от състезания.");
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AthleteExists(int id)
        {
            return _context.Athletes.Any(e => e.AthleteId == id);
        }
    }
}
