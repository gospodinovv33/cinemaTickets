
using cinemaTickets.Data.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMoviesService _service;

        public MoviesController(IMoviesService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(
    CancellationToken cancellationToken)
        {
            var allMovies = await _service.GetAllAsync(
                cancellationToken: cancellationToken);

            return View(allMovies);
        }


        public async Task<IActionResult> Filter(
    string? searchString,
    CancellationToken cancellationToken)
        {
            var allMovies = await _service.GetAllAsync(
                searchString,
                cancellationToken);

            return View("Index", allMovies);
        }


        [AllowAnonymous]
        public async Task<IActionResult> Details(
            int id,
            CancellationToken cancellationToken)
        {
            var movie = await _service.GetByIdAsync(id, cancellationToken);

            if (movie == null)
                return NotFound();

            return View(movie);
        }
    }
}
