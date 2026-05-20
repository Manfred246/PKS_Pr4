using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class AttractionsController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Details(int id)
    {
        var attraction = await context.Attractions
            .AsNoTracking()
            .Include(item => item.City)
            .FirstOrDefaultAsync(item => item.Id == id);

        return attraction is null ? NotFound() : View(attraction);
    }
}
