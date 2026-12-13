using CinemaApp.BLL.Dtos;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class MovieService
{
    private static readonly int[] AllowedAges = [0, 6, 12, 16, 18];
    private readonly IMovieRepository _movieRepo;
    private readonly ISessionRepository _sessionRepo;

    public MovieService(StorageType storage)
    {
        _movieRepo = RepositoryFactory.CreateMovieRepository(storage);
        _sessionRepo = RepositoryFactory.CreateSessionRepository(storage);
    }

    public List<MovieDto> GetAll() => _movieRepo.GetAll().Select(ToDto).ToList();

    public MovieDto GetById(int id) => ToDto(FindOrThrow(id));

    public List<MovieDto> Search(string text)
    {
        return _movieRepo.GetAll()
            .Where(m => m.Title.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Select(ToDto)
            .ToList();
    }

    public void Add(MovieDto dto)
    {
        Validate(dto, isUpdate: false);
        var movie = ToEntity(dto);
        _movieRepo.Add(movie);
        dto.Id = movie.Id;
    }

    public void Update(MovieDto dto)
    {
        FindOrThrow(dto.Id);
        Validate(dto, isUpdate: true);
        _movieRepo.Update(ToEntity(dto));
    }

    public void Delete(int id)
    {
        FindOrThrow(id);
        int sessionCount = _sessionRepo.GetAll().Count(s => s.MovieId == id);
        if (sessionCount > 0) // Q4
            throw new ArgumentException($"Bu filmin {sessionCount} seansı var, əvvəlcə onları silin");

        _movieRepo.Delete(id);
    }

    private Movie FindOrThrow(int id)
    {
        return _movieRepo.GetById(id)
            ?? throw new ArgumentException($"{id} nömrəli film tapılmadı");
    }

    private void Validate(MovieDto dto, bool isUpdate)
    {
        dto.Title = dto.Title.Trim();
        dto.Genre = dto.Genre.Trim();

        if (dto.Title == "") // Q1
            throw new ArgumentException("Filmin adı boş ola bilməz");

        bool duplicate = _movieRepo.GetAll().Any(m =>
            m.Title.Equals(dto.Title, StringComparison.OrdinalIgnoreCase) &&
            (!isUpdate || m.Id != dto.Id));
        if (duplicate) // Q1
            throw new ArgumentException($"'{dto.Title}' adlı film artıq var");

        if (dto.Genre == "")
            throw new ArgumentException("Janr boş ola bilməz");

        if (dto.DurationMinutes < 30 || dto.DurationMinutes > 300) // Q2
            throw new ArgumentException("Müddət 30 ilə 300 dəqiqə arasında olmalıdır");

        if (!AllowedAges.Contains(dto.AgeLimit)) // Q3
            throw new ArgumentException("Yaş həddi 0, 6, 12, 16 və ya 18 olmalıdır");
    }

    private static MovieDto ToDto(Movie m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Genre = m.Genre,
        DurationMinutes = m.DurationMinutes,
        AgeLimit = m.AgeLimit
    };

    private static Movie ToEntity(MovieDto dto) => new()
    {
        Id = dto.Id,
        Title = dto.Title,
        Genre = dto.Genre,
        DurationMinutes = dto.DurationMinutes,
        AgeLimit = dto.AgeLimit
    };
}
