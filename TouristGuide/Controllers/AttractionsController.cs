using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class AttractionsController : Controller
{
    private readonly TouristDbContext _db;

    public AttractionsController(TouristDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Details(int? id, CancellationToken cancellationToken)
    {
        if (id is null)
            return NotFound();

        var attraction = await _db.Attractions
            .AsNoTracking()
            .Include(a => a.City)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        if (attraction is null)
            return NotFound();

        return View(attraction);
    }
}
