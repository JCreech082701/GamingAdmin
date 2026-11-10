
using GamingAdmin;
using GamingAdmin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class GamerReviewsController : Controller
{
    private readonly GamingAdminContext _context;

    private string? _userId;

    public GamerReviewsController(GamingAdminContext context)
    {
        _context = context;
    }
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);

        _userId = User.GetUserId();
    }

    // GET: GAMERREVIEWS
    public async Task<IActionResult> Index()    
    {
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
            .FirstOrDefaultAsync(m => m.Id == id);
        if (gamerreview == null)
        {
            return NotFound();
        }

        return View(gamerreview);
    }

    // GET: GAMERREVIEWS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: GAMERREVIEWS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,GameId,Game,GenreId,Rating,IsPublished")] GamerReview GamerReview)
    {
        // Initizialize some fields
        GamerReview.CreatedBy = _userId!;
        
        if (ModelState.IsValid)
        {
            _context.Add(GamerReview);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(GamerReview);
    }

    // GET: GAMERREVIEWS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var GamerReview = await _context.GamerReview.FindAsync(id);
        if (GamerReview == null)
        {
            return NotFound();
        }
        return View(GamerReview);
    }

    // POST: GAMERREVIEWS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,GameId,Game,Genre,Rating,IsPublished")] GamerReview GamerReview)
    {
        if (id != GamerReview.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(GamerReview);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GamerReviewExists(GamerReview.Id))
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
        return View(GamerReview);
    }

    // GET: GAMERREVIEWS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var GamerReview = await _context.GamerReview
            .FirstOrDefaultAsync(m => m.Id == id);
        if (GamerReview == null)
        {
            return NotFound();
        }

        return View(GamerReview);
    }

    // POST: GAMERREVIEWS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var GamerReview = await _context.GamerReview.FindAsync(id);
        if (GamerReview != null)
        {
            _context.GamerReview.Remove(GamerReview);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool GamerReviewExists(int? id)
    {
        return _context.GamerReview.Any(e => e.Id == id);
    }
}
