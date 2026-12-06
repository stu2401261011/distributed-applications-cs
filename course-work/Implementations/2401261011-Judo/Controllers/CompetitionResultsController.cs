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
    public class CompetitionResultsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CompetitionResultsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CompetitionResults
        public async Task<IActionResult> Index(string? firstName, string? lastName,
            int? competitionId, string? category, string? medal, string? sortOrder,
            int pageNumber = 1)
        {
            var query = _context.CompetitionResults.AsNoTracking()
                .Include(r => r.Athlete).Include(r => r.Competition).AsQueryable();

            if (!string.IsNullOrWhiteSpace(firstName))
                query = query.Where(r => r.Athlete != null && r.Athlete.FirstName.Contains(firstName.Trim()));
            if (!string.IsNullOrWhiteSpace(lastName))
                query = query.Where(r => r.Athlete != null && r.Athlete.LastName.Contains(lastName.Trim()));
            if (competitionId.HasValue)
                query = query.Where(r => r.CompetitionId == competitionId.Value);
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(r => r.Competition != null && r.Competition.Category == category);
            if (!string.IsNullOrWhiteSpace(medal))
                query = query.Where(r => r.Medal == medal);

            var ordered = sortOrder switch
            {
                "name_asc" => query.OrderBy(r => r.Athlete!.FirstName),
                "name_desc" => query.OrderByDescending(r => r.Athlete!.FirstName),
                "last_asc" => query.OrderBy(r => r.Athlete!.LastName),
                "last_desc" => query.OrderByDescending(r => r.Athlete!.LastName),
                "place_asc" => query.OrderBy(r => r.Place),
                "place_desc" => query.OrderByDescending(r => r.Place),
                "wins_asc" => query.OrderBy(r => r.Wins),
                "wins_desc" => query.OrderByDescending(r => r.Wins),
                "losses_asc" => query.OrderBy(r => r.Losses),
                "losses_desc" => query.OrderByDescending(r => r.Losses),
                "points_asc" => query.OrderBy(r => r.Points),
                "points_desc" => query.OrderByDescending(r => r.Points),
                "date_asc" => query.OrderBy(r => r.RecordedAt),
                "date_desc" => query.OrderByDescending(r => r.RecordedAt),
                _ => query.OrderBy(r => r.Athlete!.FirstName)
            };

            const int pageSize = 3;
            int totalCount = await query.CountAsync();
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            pageNumber = Math.Clamp(pageNumber, 1, totalPages);

            ViewData["FirstName"] = firstName;
            ViewData["LastName"] = lastName;
            ViewData["CompetitionFilter"] = competitionId;
            ViewData["Category"] = category;
            ViewData["Medal"] = medal;
            ViewData["SortOrder"] = sortOrder ?? "name_asc";
            ViewData["PageNumber"] = pageNumber;
            ViewData["TotalPages"] = totalPages;
            ViewData["TotalCount"] = totalCount;
            ViewData["Competitions"] = new SelectList(
                await _context.Competitions.AsNoTracking().OrderBy(x => x.Name).ToListAsync(),
                "CompetitionId", "Name", competitionId);
            ViewData["Categories"] = await _context.Competitions.Select(x => x.Category)
                .Distinct().OrderBy(x => x).ToListAsync();
            ViewData["Medals"] = await _context.CompetitionResults.Select(x => x.Medal)
                .Distinct().OrderBy(x => x).ToListAsync();

            return View(await ordered.ThenBy(r => r.ResultId)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync());
        }

        // GET: CompetitionResults/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var competitionResult = await _context.CompetitionResults
                .Include(c => c.Athlete)
                .Include(c => c.Competition)
                .FirstOrDefaultAsync(m => m.ResultId == id);
            if (competitionResult == null)
            {
                return NotFound();
            }

            return View(competitionResult);
        }

        // GET: CompetitionResults/Create
        [Authorize(Roles = "User,Admin")]
        public IActionResult Create()
        {
            ViewData["AthleteId"] = new SelectList(_context.Athletes, "AthleteId", "FullName");
            ViewData["CompetitionId"] = new SelectList(_context.Competitions, "CompetitionId", "Name");
            return View();
        }

        // POST: CompetitionResults/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Create([Bind("ResultId,AthleteId,CompetitionId,Place,Wins,Losses,Points,Medal,RecordedAt")] CompetitionResult competitionResult)
        {
            if (ModelState.IsValid)
            {
                _context.Add(competitionResult);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AthleteId"] = new SelectList(_context.Athletes, "AthleteId", "FullName", competitionResult.AthleteId);
            ViewData["CompetitionId"] = new SelectList(_context.Competitions, "CompetitionId", "Name", competitionResult.CompetitionId);
            return View(competitionResult);
        }

        // GET: CompetitionResults/Edit/5
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var competitionResult = await _context.CompetitionResults.FindAsync(id);
            if (competitionResult == null)
            {
                return NotFound();
            }
            ViewData["AthleteId"] = new SelectList(_context.Athletes, "AthleteId", "FullName", competitionResult.AthleteId);
            ViewData["CompetitionId"] = new SelectList(_context.Competitions, "CompetitionId", "Name", competitionResult.CompetitionId);
            return View(competitionResult);
        }

        // POST: CompetitionResults/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("ResultId,AthleteId,CompetitionId,Place,Wins,Losses,Points,Medal,RecordedAt")] CompetitionResult competitionResult)
        {
            if (id != competitionResult.ResultId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(competitionResult);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CompetitionResultExists(competitionResult.ResultId))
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
            ViewData["AthleteId"] = new SelectList(_context.Athletes, "AthleteId", "FullName", competitionResult.AthleteId);
            ViewData["CompetitionId"] = new SelectList(_context.Competitions, "CompetitionId", "Name", competitionResult.CompetitionId);
            return View(competitionResult);
        }

        // GET: CompetitionResults/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var competitionResult = await _context.CompetitionResults
                .Include(c => c.Athlete)
                .Include(c => c.Competition)
                .FirstOrDefaultAsync(m => m.ResultId == id);
            if (competitionResult == null)
            {
                return NotFound();
            }

            return View(competitionResult);
        }

        // POST: CompetitionResults/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var competitionResult = await _context.CompetitionResults.FindAsync(id);
            if (competitionResult != null)
            {
                _context.CompetitionResults.Remove(competitionResult);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CompetitionResultExists(int id)
        {
            return _context.CompetitionResults.Any(e => e.ResultId == id);
        }
    }
}
