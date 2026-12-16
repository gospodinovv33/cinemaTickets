
using cinemaTickets.Data.Services;
using cinemaTickets.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinemaTickets.Controllers
{
    public class ProducersController : Controller
    {
        private readonly IProducersService _service;

        public ProducersController(IProducersService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(
            CancellationToken cancellationToken)
        {
            var allProducers = await _service.GetAllAsync(cancellationToken);
            return View(allProducers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Producer producer,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(producer);

            await _service.AddAsync(producer, cancellationToken);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(
            int id,
            CancellationToken cancellationToken)
        {
            var producer = await _service.GetByIdAsync(id, cancellationToken);

            if (producer == null)
                return NotFound();

            return View(producer);
        }

        public async Task<IActionResult> Edit(
            int id,
            CancellationToken cancellationToken)
        {
            var producer = await _service.GetByIdAsync(id, cancellationToken);

            if (producer == null)
                return NotFound();

            return View(producer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Producer producer,
            CancellationToken cancellationToken)
        {
            if (id != producer.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(producer);

            try
            {
                await _service.UpdateAsync(id, producer, cancellationToken);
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
            var producer = await _service.GetByIdAsync(id, cancellationToken);

            if (producer == null)
                return NotFound();

            return View(producer);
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
