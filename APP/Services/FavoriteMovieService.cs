using APP.Models;
using CORE.Authentication.Services;
using CORE.Models;
using CORE.Services;
using CORE.Session.Services;

namespace APP.Services
{
    // Manages the favorite movies of the authenticated user in session,
    // no data is saved to the database.
    public class FavoriteMovieService : Service
    {
        private readonly SessionService _sessionService;
        private readonly ICookieAuthService _cookieAuthService;
        private readonly IService<MovieRequest, MovieResponse> _movieService;

        public FavoriteMovieService(SessionService sessionService,
            ICookieAuthService cookieAuthService,
            IService<MovieRequest, MovieResponse> movieService)
        {
            _sessionService = sessionService;
            _cookieAuthService = cookieAuthService;
            _movieService = movieService;
        }

        // User's id is added to the key so that the users who log in
        // from the same browser don't see each other's favorites.
        private string Key => $"FavoriteMovies-{_cookieAuthService.UserId}";

        public List<FavoriteMovieResponse> List()
            => _sessionService.Get<List<FavoriteMovieResponse>>(Key) ?? new();

        public CommandResponse Add(int movieId)
        {
            var movie = _movieService.Single(movieId);
            if (movie is null)
                return Error("Movie not found!");

            var favorites = List();
            if (favorites.Any(favorite => favorite.MovieId == movieId))
                return Error($"\"{movie.Name}\" is already in favorites!");

            favorites.Add(new FavoriteMovieResponse
            {
                MovieId = movie.Id,
                MovieName = movie.Name,
                DirectorName = movie.DirectorNameR,
                TotalRevenue = movie.TotalRevenue
            });
            _sessionService.Set(Key, favorites);

            return Success(movieId, $"\"{movie.Name}\" added to favorites.");
        }

        public CommandResponse Remove(int movieId)
        {
            var favorites = List();
            var favorite = favorites.SingleOrDefault(favorite => favorite.MovieId == movieId);
            if (favorite is null)
                return Error("Movie not found in favorites!");

            favorites.Remove(favorite);
            _sessionService.Set(Key, favorites);

            return Success(movieId, $"\"{favorite.MovieName}\" removed from favorites.");
        }

        public void Clear() => _sessionService.Remove(Key);
    }
}
