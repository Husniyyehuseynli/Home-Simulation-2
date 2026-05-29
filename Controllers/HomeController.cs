



using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YourProject.Data;

namespace Home_Simulation_2.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var places = await _db.Places
                .Include(p => p.City)
                .Where(p => !p.IsDeleted)
                .OrderByDescending(p => p.VisitCount)
                .Take(6)
                .ToListAsync();

            return View(places);
        }

        public async Task<IActionResult> Details(int id)
        {
            var place = await _db.Places
                .Include(p => p.City)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (place == null)
                return NotFound();

            place.VisitCount++;

            await _db.SaveChangesAsync();

            return View(place);
        }
    }
}