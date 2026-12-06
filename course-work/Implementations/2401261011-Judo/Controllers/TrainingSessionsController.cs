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
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingSessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TrainingSessions
        public async Task<IActionResult> Index(string? title, string? trainingType,
            int? coachId, bool? isCancelled, string? sortOrder, int pageNumber = 1)
        {
            const int pageSize = 3;
            var query = _context.TrainingSessions.Include(t => t.Coach)
                .AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(t => t.Title.Contains(title.Trim()));
            if (!string.IsNullOrWhiteSpace(trainingType))
                query = query.Where(t => t.TrainingType.Contains(trainingType.Trim()));
            if (coachId.HasValue)
                query = query.Where(t => t.CoachId == coachId.Value);
            if (isCancelled.HasValue)
                query = query.Where(t => t.IsCancelled == isCancelled.Value);

            var ordered = sortOrder switch
            {
                "title_desc" => query.OrderByDescending(t => t.Title),
                "date" => query.OrderBy(t => t.TrainingDate),
                "date_desc" => query.OrderByDescending(t => t.TrainingDate),
                "duration" => query.OrderBy(t => t.DurationMinutes),
                "duration_desc" => query.OrderByDescending(t => t.DurationMinutes),
                "participants" => query.OrderBy(t => t.MaxParticipants),
                "participants_desc" => query.OrderByDescending(t => t.MaxParticipants),
                _ => query.OrderBy(t => t.Title)
            };

            var total = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
            pageNumber = Math.Clamp(pageNumber, 1, totalPages);

            ViewData["TitleFilter"] = title;
            ViewData["TrainingType"] = trainingType;
            ViewData["CoachFilter"] = coachId;
            ViewData["IsCancelled"] = isCancelled;
            ViewData["SortOrder"] = sortOrder;
            ViewData["CurrentPage"] = pageNumber;
            ViewData["TotalPages"] = totalPages;
            ViewData["TotalCount"] = total;
            ViewData["CoachOptions"] = new SelectList(
                await _context.Coaches.AsNoTracking().OrderBy(x => x.FirstName)
                    .ThenBy(x => x.LastName).ToListAsync(),
                "CoachId", "FullName", coachId);

            return View(await ordered.ThenBy(t => t.SessionId)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync());
        }

        // GET: TrainingSessions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingSession = await _context.TrainingSessions
                .Include(t => t.Coach)
                .FirstOrDefaultAsync(m => m.SessionId == id);
            if (trainingSession == null)
            {
                return NotFound();
            }

            return View(trainingSession);
        }

        // GET: TrainingSessions/Create
        [Authorize(Roles = "User,Admin")]
        public IActionResult Create()
        {
            ViewData["CoachId"] = new SelectList(_context.Coaches, "CoachId", "FullName");
            return View();
        }

        // POST: TrainingSessions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Create([Bind("SessionId,Title,TrainingDate,DurationMinutes,TrainingType,MaxParticipants,CoachId,Description,IsCancelled")] TrainingSession trainingSession)
        {
            if (ModelState.IsValid)
            {
                _context.Add(trainingSession);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CoachId"] = new SelectList(_context.Coaches, "CoachId", "FullName", trainingSession.CoachId);
            return View(trainingSession);
        }

        // GET: TrainingSessions/Edit/5
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingSession = await _context.TrainingSessions.FindAsync(id);
            if (trainingSession == null)
            {
                return NotFound();
            }
            ViewData["CoachId"] = new SelectList(_context.Coaches, "CoachId", "FullName", trainingSession.CoachId);
            return View(trainingSession);
        }

        // POST: TrainingSessions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("SessionId,Title,TrainingDate,DurationMinutes,TrainingType,MaxParticipants,CoachId,Description,IsCancelled")] TrainingSession trainingSession)
        {
            if (id != trainingSession.SessionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trainingSession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrainingSessionExists(trainingSession.SessionId))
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
            ViewData["CoachId"] = new SelectList(_context.Coaches, "CoachId", "FullName", trainingSession.CoachId);
            return View(trainingSession);
        }

        // GET: TrainingSessions/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingSession = await _context.TrainingSessions
                .Include(t => t.Coach)
                .FirstOrDefaultAsync(m => m.SessionId == id);
            if (trainingSession == null)
            {
                return NotFound();
            }

            return View(trainingSession);
        }

        // POST: TrainingSessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trainingSession = await _context.TrainingSessions.FindAsync(id);
            if (trainingSession != null)
            {
                _context.TrainingSessions.Remove(trainingSession);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TrainingSessionExists(int id)
        {
            return _context.TrainingSessions.Any(e => e.SessionId == id);
        }
    }
}
