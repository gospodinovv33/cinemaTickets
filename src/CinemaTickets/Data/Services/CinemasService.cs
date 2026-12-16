
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class CinemasService : ICinemasService
    {
        private readonly ApplicationDbContext _db;

        public CinemasService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Cinema>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _db.Cinemas
                .ToListAsync(cancellationToken);
        }

        public async Task<Cinema?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _db.Cinemas
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(
            Cinema cinema,
            CancellationToken cancellationToken = default)
        {
            await _db.Cinemas.AddAsync(cinema, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(
            int id,
            Cinema newCinema,
            CancellationToken cancellationToken = default)
        {
            var cinema = await _db.Cinemas
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (cinema == null)
                throw new KeyNotFoundException($"Cinema with ID {id} was not found.");

            _db.Entry(cinema).CurrentValues.SetValues(newCinema);

            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var cinema = await _db.Cinemas
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (cinema == null)
                return;

            _db.Cinemas.Remove(cinema);

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
