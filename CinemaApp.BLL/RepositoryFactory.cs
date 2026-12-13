using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL;

internal static class RepositoryFactory
{
    private static string GetFilePath(string fileName) => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "CinemaApp",
        fileName);

    public static IMovieRepository CreateMovieRepository(StorageType storage) => storage switch
    {
        StorageType.InMemory => new InMemoryMovieRepository(),
        StorageType.File => new FileMovieRepository(GetFilePath("movies.txt")),
        _ => throw new ArgumentException($"Naməlum saxlama növü: {storage}")
    };

    public static ISessionRepository CreateSessionRepository(StorageType storage) => storage switch
    {
        StorageType.InMemory => new InMemorySessionRepository(),
        StorageType.File => new FileSessionRepository(GetFilePath("sessions.txt")),
        _ => throw new ArgumentException($"Naməlum saxlama növü: {storage}")
    };

    public static ITicketRepository CreateTicketRepository(StorageType storage) => storage switch
    {
        StorageType.InMemory => new InMemoryTicketRepository(),
        StorageType.File => new FileTicketRepository(GetFilePath("tickets.txt")),
        _ => throw new ArgumentException($"Naməlum saxlama növü: {storage}")
    };
}