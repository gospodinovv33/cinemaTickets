
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class ProducersService : IProducersService
    {
        private readonly ApplicationDbContext _db;

        public ProducersService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Producer>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _db.Producers
                .ToListAsync(cancellationToken);
        }

        public async Task<Producer?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _db.Producers
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(
            Producer producer,
            CancellationToken cancellationToken = default)
        {
            await _db.Producers.AddAsync(producer, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(
            int id,
            Producer newProducer,
            CancellationToken cancellationToken = default)
        {
            var producer = await _db.Producers
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (producer == null)
                throw new KeyNotFoundException($"Producer with ID {id} was not found.");

            _db.Entry(producer).CurrentValues.SetValues(newProducer);

            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var producer = await _db.Producers
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (producer == null)
                return;

            _db.Producers.Remove(producer);

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
