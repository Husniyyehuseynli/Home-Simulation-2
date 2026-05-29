using Home_Simulation_2.Entities.Base;
using Microsoft.AspNetCore.Mvc;
using YourProject.Data;


namespace YourProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CityController : Controller
    {
        private readonly AppDbContext _context;

        public CityController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Cities.Where(x => !x.IsDeleted).ToList();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(City city)
        {
            if (!ModelState.IsValid) return View(city);

            _context.Cities.Add(city);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var city = _context.Cities.FirstOrDefault(x => x.Id == id);
            city.IsDeleted = true;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}