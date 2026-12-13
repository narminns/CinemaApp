using CinemaApp.BLL.Dtos;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class TicketService
{
    private readonly ITicketRepository _ticketRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;

    public TicketService(StorageType storage)
    {
        _ticketRepo = RepositoryFactory.CreateTicketRepository(storage);
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storage);
        _movieRepo = RepositoryFactory.CreateMovieRepository(storage);
    }

    public List<TicketDto> GetBySession(int sessionId)
    {
        var session = _sessionRepo.GetById(sessionId)
            ?? throw new ArgumentException($"{sessionId} nömrəli seans tapılmadı");
        var movie = _movieRepo.GetById(session.MovieId);

        return _ticketRepo.GetAll()
            .Where(t => t.SessionId == sessionId)
            .OrderBy(t => t.Row)
            .ThenBy(t => t.Seat)
            .Select(t => ToDto(t, session, movie))
            .ToList();
    }

    public TicketDto GetById(int ticketId)
    {
        var ticket = _ticketRepo.GetById(ticketId)
            ?? throw new ArgumentException($"{ticketId} nömrəli bilet tapılmadı");
        var session = _sessionRepo.GetById(ticket.SessionId);
        var movie = session != null ? _movieRepo.GetById(session.MovieId) : null;
        return ToDto(ticket, session, movie);
    }

    public TicketDto Sell(int sessionId, int row, int seat, string customerName, int customerAge)
    {
        var session = _sessionRepo.GetById(sessionId)
            ?? throw new ArgumentException($"{sessionId} nömrəli seans tapılmadı");

        if (session.StartTime <= DateTime.Now) // Q11
            throw new ArgumentException("Seans artıq başlayıb");

        if (row < 1 || row > 5 || seat < 1 || seat > 8) // Q12
            throw new ArgumentException("Sıra 1–5, yer 1–8 arasında olmalıdır");

        bool taken = _ticketRepo.GetAll().Any(t =>
            t.SessionId == sessionId && t.Row == row && t.Seat == seat);
        if (taken) // Q13
            throw new ArgumentException($"Sıra {row}, yer {seat} artıq satılıb");

        customerName = customerName.Trim();
        if (customerName == "") // Q15
            throw new ArgumentException("Müştərinin adı boş ola bilməz");

        var movie = _movieRepo.GetById(session.MovieId)
            ?? throw new ArgumentException($"{session.MovieId} nömrəli film tapılmadı");
        if (customerAge < movie.AgeLimit) // Q14
            throw new ArgumentException($"Bu film {movie.AgeLimit}+ yaş üçündür");

        var ticket = new Ticket
        {
            SessionId = sessionId,
            Row = row,
            Seat = seat,
            CustomerName = customerName,
            Price = session.Price,
            SoldAt = DateTime.Now
        };
        _ticketRepo.Add(ticket);

        return ToDto(ticket, session, movie);
    }

    public void Refund(int ticketId)
    {
        var ticket = _ticketRepo.GetById(ticketId)
            ?? throw new ArgumentException($"{ticketId} nömrəli bilet tapılmadı");

        var session = _sessionRepo.GetById(ticket.SessionId);
        if (session != null && (session.StartTime - DateTime.Now).TotalMinutes < 60) // Q16
            throw new ArgumentException("Seansa 60 dəqiqədən az qalıb, bilet qaytarıla bilməz");

        _ticketRepo.Delete(ticketId);
    }

    private static TicketDto ToDto(Ticket t, Session? session, Movie? movie) => new()
    {
        Id = t.Id,
        SessionId = t.SessionId,
        MovieTitle = movie?.Title ?? "Naməlum",
        SessionStartTime = session?.StartTime ?? DateTime.MinValue,
        Hall = session?.Hall ?? 0,
        Row = t.Row,
        Seat = t.Seat,
        CustomerName = t.CustomerName,
        Price = t.Price,
        SoldAt = t.SoldAt
    };
}