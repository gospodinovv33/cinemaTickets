
using cinemaTickets.Models;

namespace cinemaTickets.Data.Services
{
    public interface IMoviesService
    {
        Task<IEnumerable<Movie>> GetAllAsync(
            string? searchString = null,
            CancellationToken cancellationToken = default);

        Task<IEnumerable<Movie>> SearchAsync(
            string searchString,
            CancellationToken cancellationToken = default);

        Task<Movie?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            Movie movie,
            CancellationToken cancellationToken = default);

        Task UpdateAsync(
            int id,
            Movie newMovie,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}
