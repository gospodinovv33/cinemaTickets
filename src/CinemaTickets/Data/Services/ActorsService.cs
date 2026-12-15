
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class ActorsService : IActorsService
    {
        private readonly ApplicationDbContext _db;

        public ActorsService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Actor>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _db.Actors
                .ToListAsync(cancellationToken);
        }

        public async Task<Actor?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _db.Actors
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(
            Actor actor,
            CancellationToken cancellationToken = default)
        {
            await _db.Actors.AddAsync(actor, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(
            int id,
            Actor newActor,
            CancellationToken cancellationToken = default)
        {
            var actor = await _db.Actors
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (actor == null)
                throw new KeyNotFoundException($"Actor with ID {id} was not found.");

            _db.Entry(actor).CurrentValues.SetValues(newActor);

            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var actor = await _db.Actors
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (actor == null)
                return;

            _db.Actors.Remove(actor);

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
