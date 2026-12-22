
using cinemaTickets.Models;
using Microsoft.EntityFrameworkCore;

namespace cinemaTickets.Data.Services
{
    public class MoviesService : IMoviesService
    {
        private readonly ApplicationDbContext _db;

        public MoviesService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Movie>> GetAllAsync(
    string? searchString = null,
    CancellationToken cancellationToken = default)
        {
            IQueryable<Movie> movies = _db.Movies
                .Include(x => x.Cinema);

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                movies = movies.Where(m =>
                    m.Name.Contains(searchString) ||
                    m.Description.Contains(searchString));
            }

            return await movies.ToListAsync(cancellationToken);
        }

        public async Task<Movie?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _db.Movies
                .Include(x => x.Cinema)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task AddAsync(
            Movie movie,
            CancellationToken cancellationToken = default)
        {
            await _db.Movies.AddAsync(movie, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(
            int id,
            Movie newMovie,
            CancellationToken cancellationToken = default)
        {
            var movie = await _db.Movies
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (movie == null)
                throw new KeyNotFoundException($"Movie with ID {id} was not found.");

            _db.Entry(movie).CurrentValues.SetValues(newMovie);

            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var movie = await _db.Movies
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (movie == null)
                return;

            _db.Movies.Remove(movie);

            await _db.SaveChangesAsync(cancellationToken);
        }


        public async Task<IEnumerable<Movie>> SearchAsync(
            string searchString,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(searchString))
                return await GetAllAsync(
    searchString: searchString,
    cancellationToken: cancellationToken);

            return await _db.Movies
            .Include(m => m.Cinema)
            .Where(m =>
                (m.Name != null && m.Name.Contains(searchString)) ||
                (m.Description != null && m.Description.Contains(searchString)))
            .ToListAsync(cancellationToken);
        }

    }
}
