using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MvcMovie.Data;
using MvcMovie.Models;

namespace MvcMovie.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MvcMovieContext _context;

        public MoviesController(MvcMovieContext context)
        {
            _context = context;
        }

        // GET: Movies
        public async Task<IActionResult> Index(string movieGenre, string searchString, int? year)
        {
            if (_context.Movie == null)
            {
                return Problem("Entity set 'MvcMovieContext.Movie' is null.");
            }

            // Get list of genres
            var genreList = await _context.Movie
                .Where(m => !string.IsNullOrEmpty(m.Genre))
                .Select(m => m.Genre!)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            // Get list of years
            var yearList = await _context.Movie
                .Select(m => m.ReleaseDate.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();

            // Base query
            var movies = from m in _context.Movie select m;

            if (!string.IsNullOrEmpty(searchString))
                movies = movies.Where(m => !string.IsNullOrEmpty(m.Title) &&
                                           m.Title.ToUpper().Contains(searchString.ToUpper()));

            if (!string.IsNullOrEmpty(movieGenre))
                movies = movies.Where(m => m.Genre == movieGenre);

            if (year.HasValue)
                movies = movies.Where(m => m.ReleaseDate.Year >= year.Value);

            // Build ViewModel
            var movieGenreVM = new MovieGenreViewModel
            {
                Movies = await movies.ToListAsync(),
                Genres = new SelectList(genreList, movieGenre),
                Years = new SelectList(yearList, year),
                MovieGenre = movieGenre,
                Year = year,
                SearchString = searchString
            };

            return View(movieGenreVM);
        }

        // Other actions (Details, Create, Edit, Delete) remain unchanged
        // ...
        private bool MovieExists(int id) => _context.Movie.Any(e => e.Id == id);
    }
}
