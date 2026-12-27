#nullable disable
using APP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MoviesMVC.Controllers
{
    [Authorize] // favorites belong to the authenticated user
    public class FavoriteMoviesController : Controller
    {
        private readonly FavoriteMovieService _favoriteMovieService;

        public FavoriteMoviesController(FavoriteMovieService favoriteMovieService)
        {
            _favoriteMovieService = favoriteMovieService;
        }

        // GET: FavoriteMovies
        public IActionResult Index()
        {
            return View(_favoriteMovieService.List());
        }

        // GET: FavoriteMovies/Add?movieId=5
        public IActionResult Add(int movieId)
        {
            var response = _favoriteMovieService.Add(movieId);
            TempData["Message"] = response.Message;
            return RedirectToAction("Index", "Movies");
        }

        // GET: FavoriteMovies/Remove?movieId=5
        public IActionResult Remove(int movieId)
        {
            var response = _favoriteMovieService.Remove(movieId);
            TempData["Message"] = response.Message;
            return RedirectToAction(nameof(Index));
        }

        // GET: FavoriteMovies/Clear
        public IActionResult Clear()
        {
            _favoriteMovieService.Clear();
            TempData["Message"] = "All favorite movies cleared.";
            return RedirectToAction(nameof(Index));
        }
    }
}
