using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class CitiesController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var cities = context.Cities
            .AsNoTracking()
            .OrderBy(city => city.Name)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            cities = cities.Where(city => EF.Functions.Like(city.Name, $"%{term}%"));
            ViewData["Search"] = term;
        }

        return View(await cities.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var city = await context.Cities
            .AsNoTracking()
            .Include(city => city.Attractions.OrderBy(attraction => attraction.Name))
            .FirstOrDefaultAsync(city => city.Id == id);

        return city is null ? NotFound() : View(city);
    }
}
