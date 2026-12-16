
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class CinemasController : Controller
    {
        private readonly ICinemasService _service;

        public CinemasController(ICinemasService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(
            CancellationToken cancellationToken)
        {
            var allCinemas = await _service.GetAllAsync(cancellationToken);
            return View(allCinemas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Cinema cinema,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(cinema);

            await _service.AddAsync(cinema, cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(
            int id,
            CancellationToken cancellationToken)
        {
            var cinema = await _service.GetByIdAsync(id, cancellationToken);

            if (cinema == null)
                return NotFound();

            return View(cinema);
        }

        public async Task<IActionResult> Edit(
            int id,
            CancellationToken cancellationToken)
        {
            var cinema = await _service.GetByIdAsync(id, cancellationToken);

            if (cinema == null)
                return NotFound();

            return View(cinema);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Cinema cinema,
            CancellationToken cancellationToken)
        {
            if (id != cinema.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(cinema);

            try
            {
                await _service.UpdateAsync(id, cinema, cancellationToken);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(
            int id,
            CancellationToken cancellationToken)
        {
            var cinema = await _service.GetByIdAsync(id, cancellationToken);

            if (cinema == null)
                return NotFound();

            return View(cinema);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            int id,
            CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(id, cancellationToken);

            return RedirectToAction(nameof(Index));
        }
    }
}
