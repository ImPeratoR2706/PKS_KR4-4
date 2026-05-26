using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class CitiesController : Controller
{
    private readonly TouristDbContext _db;

    public CitiesController(TouristDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? q, CancellationToken cancellationToken)
    {
        var query = _db.Cities.AsNoTracking().OrderBy(c => c.Name);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            return View(await query
                .Where(c => c.Name.Contains(term))
                .ToListAsync(cancellationToken));
        }

        return View(await query.ToListAsync(cancellationToken));
    }

    public async Task<IActionResult> Details(int? id, CancellationToken cancellationToken)
    {
        if (id is null)
            return NotFound();

        var city = await _db.Cities
            .AsNoTracking()
            .Include(c => c.Attractions.OrderBy(a => a.Name))
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (city is null)
            return NotFound();

        return View(city);
    }
}
