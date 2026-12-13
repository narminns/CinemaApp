using CinemaApp.BLL.Dtos;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class ReportService
{
    private readonly IMovieRepository _movieRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly ITicketRepository _ticketRepo;

    public ReportService(StorageType storage)
    {
        _movieRepo = RepositoryFactory.CreateMovieRepository(storage);
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storage);
        _ticketRepo = RepositoryFactory.CreateTicketRepository(storage);
    }

    public List<MovieRevenueDto> GetRevenueByMovie()
    {
        var movies = _movieRepo.GetAll();
        var sessionToMovie = _sessionRepo.GetAll().ToDictionary(s => s.Id, s => s.MovieId);
        var tickets = _ticketRepo.GetAll();

        var grouped = tickets
            .Where(t => sessionToMovie.ContainsKey(t.SessionId))
            .GroupBy(t => sessionToMovie[t.SessionId])
            .ToDictionary(g => g.Key, g => new { Count = g.Count(), Sum = g.Sum(t => t.Price) });

        return movies
            .Select(m =>
            {
                var stat = grouped.GetValueOrDefault(m.Id);
                return new MovieRevenueDto
                {
                    MovieTitle = m.Title,
                    TicketCount = stat?.Count ?? 0,
                    Revenue = stat?.Sum ?? 0m
                };
            })
            .OrderByDescending(r => r.Revenue)
            .ThenBy(r => r.MovieTitle)
            .ToList();
    }

    public List<SessionOccupancyDto> GetSessionOccupancy()
    {
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id);
        var ticketCounts = _ticketRepo.GetAll()
            .GroupBy(t => t.SessionId)
            .ToDictionary(g => g.Key, g => g.Count());

        return _sessionRepo.GetAll()
            .OrderBy(s => s.StartTime)
            .Select(s => new SessionOccupancyDto
            {
                MovieTitle = movies.GetValueOrDefault(s.MovieId)?.Title ?? "Naməlum",
                StartTime = s.StartTime,
                Hall = s.Hall,
                SoldCount = ticketCounts.GetValueOrDefault(s.Id, 0)
            })
            .ToList();
    }
}