using GamingAdmin;
using GamingAdmin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "critic")]
public class GamerReviewsController : Controller
{
    private readonly GamingAdminContext _context;

    // The logged in user
    private string? _userId;

    // Constructor
    public GamerReviewsController(GamingAdminContext context)
    {
        _context = context;
    }

    // User is not available when constructor is called.
    // OnActionExecuting() is called after constructor is called, but before action method is called.
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);

        _userId = User.GetUserId();
    }

    // GET: GAMERREVIEWS
    public async Task<IActionResult> Index()
    {
        // Get reviews for the logged in user (My Reviews)
        var reviews = await _context.GamerReview
            .Where(m => m.CreatedBy == _userId)
            .Include(m => m.Game)
            .ToListAsync();

        return View(reviews);
    }

    // GET: GAMERREVIEWS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var gamerreview = await _context.GamerReview
            .Where(m => m.CreatedBy == _userId)
            .Include(m => m.Game)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (gamerreview == null)
        {
            return NotFound();
        }

        return View(gamerreview);
    }

    // GET: GAMERREVIEWS/Create
    public IActionResult Create(int gameId)
    {
        ViewBag.GameId = gameId;

        return View();
    }

    // POST: GAMERREVIEWS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,GameId,Description,Rating,IsPublished")] GamerReview gamerReview)
    {
        // Initialize some fields
        gamerReview.CreatedBy = _userId!;
        gamerReview.CreatedDate = DateTime.Now;

        if (ModelState.IsValid)
        {
            _context.Add(gamerReview);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.GameId = gamerReview.GameId;

        return View(gamerReview);
    }

    // GET: GAMERREVIEWS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var gamerreview = await _context.GamerReview.FindAsync(id);
        if (gamerreview == null)
        {
            return NotFound();
        }
        return View(gamerreview);
    }

    // POST: GAMERREVIEWS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,GameId,Description,Rating,IsPublished,CreatedBy,CreatedDate")] GamerReview gamerreview)
    {
        if (id != gamerreview.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(gamerreview);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GamerReviewExists(gamerreview.Id))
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
        return View(gamerreview);
    }

    // GET: GAMERREVIEWS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var gamerreview = await _context.GamerReview
            .Include(m => m.Game)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (gamerreview == null)
        {
            return NotFound();
        }

        return View(gamerreview);
    }

    // POST: GAMERREVIEWS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var gamerreview = await _context.GamerReview.FindAsync(id);
        if (gamerreview != null)
        {
            _context.GamerReview.Remove(gamerreview);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool GamerReviewExists(int? id)
    {
        return _context.GamerReview.Any(e => e.Id == id);
    }
}
