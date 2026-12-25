using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _88242020347_LuBichHa.Data;
using _88242020347_LuBichHa.Models;

namespace _88242020347_LuBichHa.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Kiểm tra tên DbSet trong Data/ApplicationDbContext.cs (là _context.Movie hay _context.Movies)
            var featured = await _context.Movies
                .Include(m => m.GenreObj)
                .OrderByDescending(m => m.ID)
                .Take(6)
                .ToListAsync();

            return View(featured);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}