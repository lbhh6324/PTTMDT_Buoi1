using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _88242020347_LuBichHa.Data;
using _88242020347_LuBichHa.Models;

namespace _88242020347_LuBichHa.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public MoviesController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var movies = _context.Movies.Include(m => m.GenreObj);
        return View(await movies.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies
            .Include(m => m.GenreObj)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    public IActionResult Create()
    {
        ViewBag.Genres = new SelectList(_context.Genres, "ID", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,Title,Summary,ReleaseDate,Genre,Price,Rated,PictureUpload")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(movie.PictureUpload.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await movie.PictureUpload.CopyToAsync(fileStream);
                }
                movie.PicturePath = "/images/" + uniqueFileName;
            }

            if (int.TryParse(movie.Genre, out int genreId))
            {
                movie.GenreID = genreId;
            }

            _context.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Genres = new SelectList(_context.Genres, "ID", "Name", movie.Genre);
        return View(movie);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        ViewBag.Genres = new SelectList(_context.Genres, "ID", "Name", movie.Genre);
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ID,Title,Summary,ReleaseDate,Genre,Price,Rated,PicturePath,PictureUpload")] Movie movie)
    {
        if (id != movie.ID) return NotFound();

        if (ModelState.IsValid)
        {
            if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(movie.PictureUpload.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await movie.PictureUpload.CopyToAsync(fileStream);
                }
                movie.PicturePath = "/images/" + uniqueFileName;
            }

            if (int.TryParse(movie.Genre, out int genreId))
            {
                movie.GenreID = genreId;
            }

            _context.Update(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Genres = new SelectList(_context.Genres, "ID", "Name", movie.Genre);
        return View(movie);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var movie = await _context.Movies
            .Include(m => m.GenreObj)
            .FirstOrDefaultAsync(m => m.ID == id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null) _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}