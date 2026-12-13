using CinemaApp.BLL.Dtos;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class SessionService
{
    private const int CleaningMinutes = 15;
    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;
    private readonly ITicketRepository _ticketRepo;

    public SessionService(StorageType storage)
    {
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storage);
        _movieRepo = RepositoryFactory.CreateMovieRepository(storage);
        _ticketRepo = RepositoryFactory.CreateTicketRepository(storage);
    }

    public List<SessionDto> GetAll()
    {
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id);
        var tickets = _ticketRepo.GetAll();

        return _sessionRepo.GetAll()
            .OrderBy(s => s.StartTime)
            .Select(s => ToDto(s, movies.GetValueOrDefault(s.MovieId), tickets))
            .ToList();
    }

    public List<SessionDto> GetToday()
    {
        return GetAll().Where(s => s.StartTime.Date == DateTime.Today).ToList();
    }

    public SessionDto GetById(int id)
    {
        var session = FindOrThrow(id);
        var movie = _movieRepo.GetById(session.MovieId);
        return ToDto(session, movie, _ticketRepo.GetAll());
    }

    public void Add(SessionDto dto)
    {
        Validate(dto, isUpdate: false);
        var session = ToEntity(dto);
        _sessionRepo.Add(session);
        dto.Id = session.Id;
    }

    public void Update(SessionDto dto)
    {
        var existing = FindOrThrow(dto.Id);
        int soldCount = _ticketRepo.GetAll().Count(t => t.SessionId == dto.Id);
        if (soldCount > 0 && (existing.MovieId != dto.MovieId || existing.Hall != dto.Hall)) // Q10
            throw new ArgumentException($"Bu seansa {soldCount} bilet satılıb");

        Validate(dto, isUpdate: true);
        _sessionRepo.Update(ToEntity(dto));
    }

    public void Delete(int id)
    {
        FindOrThrow(id);
        int soldCount = _ticketRepo.GetAll().Count(t => t.SessionId == id);
        if (soldCount > 0) // Q10
            throw new ArgumentException($"Bu seansa {soldCount} bilet satılıb");

        _sessionRepo.Delete(id);
    }

    private Session FindOrThrow(int id)
    {
        return _sessionRepo.GetById(id)
            ?? throw new ArgumentException($"{id} nömrəli seans tapılmadı");
    }

    private void Validate(SessionDto dto, bool isUpdate)
    {
        var movie = _movieRepo.GetById(dto.MovieId)
            ?? throw new ArgumentException($"{dto.MovieId} nömrəli film tapılmadı"); // Q5

        if (dto.Hall < 1 || dto.Hall > 3) // Q6
            throw new ArgumentException("Belə zal yoxdur");

        if (dto.Price <= 0) // Q7
            throw new ArgumentException("Qiymət 0-dan böyük olmalıdır");

        if (dto.StartTime <= DateTime.Now) // Q8
            throw new ArgumentException("Seans keçmiş vaxtda ola bilməz");

        // Q9: Toqquşma yoxlaması (başlama + film müddəti + 15 dəq təmizlik)
        DateTime newStart = dto.StartTime;
        DateTime newEnd = newStart.AddMinutes(movie.DurationMinutes + CleaningMinutes);
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id);

        foreach (var existing in _sessionRepo.GetAll())
        {
            if (existing.Hall != dto.Hall) continue;
            if (isUpdate && existing.Id == dto.Id) continue;

            var existingMovie = movies.GetValueOrDefault(existing.MovieId);
            int duration = existingMovie?.DurationMinutes ?? 0;
            DateTime existingStart = existing.StartTime;
            DateTime existingEnd = existingStart.AddMinutes(duration + CleaningMinutes);

            if (newStart < existingEnd && existingStart < newEnd)
            {
                string title = existingMovie?.Title ?? "Naməlum";
                throw new ArgumentException(
                    $"Zal {dto.Hall} bu vaxtda məşğuldur: {existingStart:HH:mm}–{existingEnd:HH:mm} '{title}'");
            }
        }
    }

    private static SessionDto ToDto(Session s, Movie? movie, List<Ticket> tickets)
    {
        int duration = movie?.DurationMinutes ?? 0;
        return new SessionDto
        {
            Id = s.Id,
            MovieId = s.MovieId,
            MovieTitle = movie?.Title ?? "Naməlum",
            AgeLimit = movie?.AgeLimit ?? 0,
            Hall = s.Hall,
            StartTime = s.StartTime,
            EndTime = s.StartTime.AddMinutes(duration + CleaningMinutes),
            Price = s.Price,
            SoldCount = tickets.Count(t => t.SessionId == s.Id)
        };
    }

    private static Session ToEntity(SessionDto dto) => new()
    {
        Id = dto.Id,
        MovieId = dto.MovieId,
        Hall = dto.Hall,
        StartTime = dto.StartTime,
        Price = dto.Price
    };
}