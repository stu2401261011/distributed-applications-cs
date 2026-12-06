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
    public class BeltsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BeltsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Belts
        public async Task<IActionResult> Index(string? color, int? rank,
            int? minimumAge, bool? isAdvanced, string? sortOrder, int page = 1)
        {
            const int pageSize = 3;
            var query = _context.Belts.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(color))
                query = query.Where(b => b.Color.Contains(color.Trim()));
            if (rank.HasValue)
                query = query.Where(b => b.Rank == rank.Value);
            if (minimumAge.HasValue)
                query = query.Where(b => b.MinimumAge == minimumAge.Value);
            if (isAdvanced.HasValue)
                query = query.Where(b => b.IsAdvanced == isAdvanced.Value);

            var ordered = sortOrder switch
            {
                "color_desc" => query.OrderByDescending(b => b.Color),
                "rank" => query.OrderBy(b => b.Rank),
                "rank_desc" => query.OrderByDescending(b => b.Rank),
                "age" => query.OrderBy(b => b.MinimumAge),
                "age_desc" => query.OrderByDescending(b => b.MinimumAge),
                "date" => query.OrderBy(b => b.CreatedAt),
                "date_desc" => query.OrderByDescending(b => b.CreatedAt),
                _ => query.OrderBy(b => b.Color)
            };

            int totalCount = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            page = Math.Clamp(page, 1, totalPages);

            ViewData["Color"] = color;
            ViewData["Rank"] = rank;
            ViewData["MinimumAge"] = minimumAge;
            ViewData["IsAdvanced"] = isAdvanced;
            ViewData["SortOrder"] = sortOrder ?? "color";
            ViewData["TotalCount"] = totalCount;
            ViewData["TotalPages"] = totalPages;
            ViewData["CurrentPage"] = page;

            return View(await ordered.ThenBy(b => b.BeltId)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync());
        }

        // GET: Belts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var belt = await _context.Belts
                .FirstOrDefaultAsync(m => m.BeltId == id);
            if (belt == null)
            {
                return NotFound();
            }

            return View(belt);
        }

        // GET: Belts/Create
        [Authorize(Roles = "User,Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Belts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Create([Bind("BeltId,Color,Rank,MinimumAge,Description,IsAdvanced,CreatedAt")] Belt belt)
        {
            if (ModelState.IsValid)
            {
                _context.Add(belt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(belt);
        }

        // GET: Belts/Edit/5
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var belt = await _context.Belts.FindAsync(id);
            if (belt == null)
            {
                return NotFound();
            }
            return View(belt);
        }

        // POST: Belts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("BeltId,Color,Rank,MinimumAge,Description,IsAdvanced,CreatedAt")] Belt belt)
        {
            if (id != belt.BeltId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(belt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BeltExists(belt.BeltId))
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
            return View(belt);
        }

        // GET: Belts/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var belt = await _context.Belts
                .FirstOrDefaultAsync(m => m.BeltId == id);
            if (belt == null)
            {
                return NotFound();
            }

            return View(belt);
        }

        // POST: Belts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var belt = await _context.Belts.FindAsync(id);
            if (belt != null)
            {
                _context.Belts.Remove(belt);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && sqlEx.Number == 547)
            {
                return View("~/Views/Shared/DeleteBlocked.cshtml", (object)"Този колан е присвоен на състезатели. Първо променете техния колан.");
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BeltExists(int id)
        {
            return _context.Belts.Any(e => e.BeltId == id);
        }
    }
}
