
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class ActorsController : Controller
    {
        private readonly IActorsService _service;

        public ActorsController(IActorsService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(
            CancellationToken cancellationToken)
        {
            var allActors = await _service.GetAllAsync(cancellationToken);
            return View(allActors);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Actor actor,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(actor);

            await _service.AddAsync(actor, cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(
            int id,
            CancellationToken cancellationToken)
        {
            var actor = await _service.GetByIdAsync(id, cancellationToken);

            if (actor == null)
                return NotFound();

            return View(actor);
        }

        public async Task<IActionResult> Edit(
            int id,
            CancellationToken cancellationToken)
        {
            var actor = await _service.GetByIdAsync(id, cancellationToken);

            if (actor == null)
                return NotFound();

            return View(actor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Actor actor,
            CancellationToken cancellationToken)
        {
            if (id != actor.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(actor);

            try
            {
                await _service.UpdateAsync(id, actor, cancellationToken);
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
            var actor = await _service.GetByIdAsync(id, cancellationToken);

            if (actor == null)
                return NotFound();

            return View(actor);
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
