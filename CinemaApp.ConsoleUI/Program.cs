using System.Globalization;
using System.Text;
using CinemaApp.BLL;
using CinemaApp.BLL.Dtos;
using CinemaApp.BLL.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Saxlama yerini yalnız bu sətir seçir: StorageType.File və ya StorageType.InMemory
var storage = StorageType.File;

var movieService = new MovieService(storage);
var sessionService = new SessionService(storage);
var ticketService = new TicketService(storage);
var reportService = new ReportService(storage);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=========== KİNOTEATR KASSASI ===========");
    Console.WriteLine("1. Filmlər");
    Console.WriteLine("2. Seanslar");
    Console.WriteLine("3. Bilet kassası");
    Console.WriteLine("4. Hesabatlar");
    Console.WriteLine("0. Çıxış");

    string choice = ReadText("Seçim: ");
    if (choice == "0") break;

    switch (choice)
    {
        case "1": MoviesMenu(); break;
        case "2": SessionsMenu(); break;
        case "3": BoxOfficeMenu(); break;
        case "4": ReportsMenu(); break;
        default: Console.WriteLine("Yanlış seçim"); break;
    }
}

void MoviesMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("----- FİLMLƏR -----");
        Console.WriteLine("1. Siyahı      2. Əlavə et     3. Yenilə");
        Console.WriteLine("4. Sil         5. Axtar        0. Geri");
        string choice = ReadText("Seçim: ");
        if (choice == "0") return;

        RunSafe(() =>
        {
            switch (choice)
            {
                case "1": PrintMovies(movieService.GetAll()); break;
                case "2": AddMovie(); break;
                case "3": UpdateMovie(); break;
                case "4": DeleteMovie(); break;
                case "5": SearchMovies(); break;
                default: Console.WriteLine("Yanlış seçim"); break;
            }
        });
    }
}

void SessionsMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("----- SEANSLAR -----");
        Console.WriteLine("1. Siyahı           2. Əlavə et     3. Yenilə");
        Console.WriteLine("4. Sil              5. Bugünkü      0. Geri");
        string choice = ReadText("Seçim: ");
        if (choice == "0") return;

        RunSafe(() =>
        {
            switch (choice)
            {
                case "1": PrintSessions(sessionService.GetAll(), "SEANSLAR (vaxta görə)"); break;
                case "2": AddSession(); break;
                case "3": UpdateSession(); break;
                case "4": DeleteSession(); break;
                case "5": PrintSessions(sessionService.GetToday(), "BUGÜNKÜ SEANSLAR"); break;
                default: Console.WriteLine("Yanlış seçim"); break;
            }
        });
    }
}

void BoxOfficeMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("----- BİLET KASSASI -----");
        Console.WriteLine("1. Oturacaq xəritəsi    2. Bilet sat");
        Console.WriteLine("3. Bileti qaytar        4. Seansın biletləri    0. Geri");
        string choice = ReadText("Seçim: ");
        if (choice == "0") return;

        RunSafe(() =>
        {
            switch (choice)
            {
                case "1": ShowSeatMap(); break;
                case "2": SellTicket(); break;
                case "3": RefundTicket(); break;
                case "4": ShowSessionTickets(); break;
                default: Console.WriteLine("Yanlış seçim"); break;
            }
        });
    }
}

void ReportsMenu()
{
    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("----- HESABATLAR -----");
        Console.WriteLine("1. Film üzrə gəlir    2. Seans doluluğu    0. Geri");
        string choice = ReadText("Seçim: ");
        if (choice == "0") return;

        RunSafe(() =>
        {
            switch (choice)
            {
                case "1": ShowMovieRevenue(); break;
                case "2": ShowSessionOccupancy(); break;
                default: Console.WriteLine("Yanlış seçim"); break;
            }
        });
    }
}

// --- FİLMLƏR ---
void PrintMovies(List<MovieDto> movies)
{
    if (movies.Count == 0)
    {
        Console.WriteLine("Film tapılmadı.");
        return;
    }

    Console.WriteLine($" {"Id",-3} {"Ad",-20} {"Janr",-14} {"Müddət",-8} {"Yaş"}");
    foreach (var m in movies)
        Console.WriteLine($" {m.Id,-3} {m.Title,-20} {m.Genre,-14} {m.DurationMinutes + " dəq",-8} {m.AgeLimit}+");
}

void AddMovie()
{
    var dto = new MovieDto
    {
        Title = ReadText("Ad: "),
        Genre = ReadText("Janr: "),
        DurationMinutes = ReadInt("Müddət (dəqiqə): "),
        AgeLimit = ReadInt("Yaş həddi (0, 6, 12, 16, 18): ")
    };
    movieService.Add(dto);
    Console.WriteLine($"Film əlavə olundu: #{dto.Id} {dto.Title}");
}

void UpdateMovie()
{
    int id = ReadInt("Film Id: ");
    var dto = movieService.GetById(id);
    Console.WriteLine($"Hazırkı: {dto.Title} | {dto.Genre} | {dto.DurationMinutes} dəq | {dto.AgeLimit}+");

    dto.Title = ReadText("Yeni ad: ");
    dto.Genre = ReadText("Yeni janr: ");
    dto.DurationMinutes = ReadInt("Yeni müddət (dəq): ");
    dto.AgeLimit = ReadInt("Yeni yaş həddi: ");
    movieService.Update(dto);
    Console.WriteLine("Film yeniləndi.");
}

void DeleteMovie()
{
    int id = ReadInt("Silinəcək film Id: ");
    movieService.Delete(id);
    Console.WriteLine("Film silindi.");
}

void SearchMovies()
{
    string text = ReadText("Axtarış sözü: ");
    PrintMovies(movieService.Search(text));
}

// --- SEANSLAR ---
void PrintSessions(List<SessionDto> sessions, string title)
{
    Console.WriteLine($"----- {title} -----");
    if (sessions.Count == 0)
    {
        Console.WriteLine("Seans tapılmadı.");
        return;
    }

    Console.WriteLine($" {"Id",-3} {"Film",-20} {"Zal",-4} {"Vaxt",-18} {"Qiymət",-8} {"Yer"}");
    foreach (var s in sessions)
    {
        string time = $"{s.StartTime:dd.MM HH:mm}–{s.EndTime:HH:mm}";
        string price = s.Price.ToString("0.00", CultureInfo.InvariantCulture);
        Console.WriteLine($" {s.Id,-3} {s.MovieTitle,-20} {s.Hall,-4} {time,-18} {price,-8} {s.SoldCount}/40");
    }
}

void AddSession()
{
    PrintMovies(movieService.GetAll());
    var dto = new SessionDto
    {
        MovieId = ReadInt("Film Id: "),
        Hall = ReadInt("Zal (1-3): "),
        StartTime = ReadDateTime("Başlama (gg.aa.iiii ss:dd): "),
        Price = ReadDecimal("Qiymət: ")
    };
    sessionService.Add(dto);
    Console.WriteLine($"Seans əlavə olundu: #{dto.Id}");
}

void UpdateSession()
{
    int id = ReadInt("Seans Id: ");
    var dto = sessionService.GetById(id);
    Console.WriteLine($"Hazırkı: {dto.MovieTitle} | Zal {dto.Hall} | {dto.StartTime:dd.MM.yyyy HH:mm} | {dto.Price:0.00} AZN");

    dto.MovieId = ReadInt("Yeni film Id: ");
    dto.Hall = ReadInt("Yeni zal (1-3): ");
    dto.StartTime = ReadDateTime("Yeni başlama (gg.aa.iiii ss:dd): ");
    dto.Price = ReadDecimal("Yeni qiymət: ");
    sessionService.Update(dto);
    Console.WriteLine("Seans yeniləndi.");
}

void DeleteSession()
{
    int id = ReadInt("Silinəcək seans Id: ");
    sessionService.Delete(id);
    Console.WriteLine("Seans silindi.");
}

// --- KASSA ---
void DrawSeatMap(SessionDto session, List<TicketDto> tickets)
{
    Console.WriteLine($"{session.MovieTitle} | Zal {session.Hall} | {session.StartTime:dd.MM.yyyy HH:mm} | {session.Price.ToString("0.00", CultureInfo.InvariantCulture)} AZN | {session.AgeLimit}+");
    Console.WriteLine();
    Console.WriteLine("            ====== EKRAN ======");
    Console.WriteLine("       1  2  3  4  5  6  7  8");

    var taken = tickets.Select(t => (t.Row, t.Seat)).ToHashSet();
    for (int r = 1; r <= 5; r++)
    {
        Console.Write($"  {r}   ");
        for (int s = 1; s <= 8; s++)
            Console.Write(taken.Contains((r, s)) ? "[X]" : "[ ]");
        Console.WriteLine();
    }
    Console.WriteLine($"  [ ] boş   [X] satılıb   Boş yer: {40 - tickets.Count}");
}

void ShowSeatMap()
{
    int sessionId = ReadInt("Seans Id: ");
    var session = sessionService.GetById(sessionId);
    var tickets = ticketService.GetBySession(sessionId);
    DrawSeatMap(session, tickets);
}

void SellTicket()
{
    int sessionId = ReadInt("Seans Id: ");
    var session = sessionService.GetById(sessionId);
    var tickets = ticketService.GetBySession(sessionId);
    DrawSeatMap(session, tickets);
    Console.WriteLine();

    int row = ReadInt("Sıra: ");
    int seat = ReadInt("Yer: ");
    string name = ReadText("Müştərinin adı: ");
    int age = ReadInt("Müştərinin yaşı: ");

    var sold = ticketService.Sell(sessionId, row, seat, name, age);
    Console.WriteLine($"Bilet satıldı: #{sold.Id} | {sold.MovieTitle} | {sold.SessionStartTime:dd.MM.yyyy HH:mm}");
    Console.WriteLine($"Zal {sold.Hall} | Sıra {sold.Row}, Yer {sold.Seat} | {sold.Price.ToString("0.00", CultureInfo.InvariantCulture)} AZN");
}

void RefundTicket()
{
    int ticketId = ReadInt("Bilet Id: ");
    var ticket = ticketService.GetById(ticketId);
    Console.WriteLine($"#{ticket.Id} | {ticket.MovieTitle} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm} | Sıra {ticket.Row}, Yer {ticket.Seat}");
    string confirm = ReadText("Qaytarılsın? (b/x): ").Trim().ToLowerInvariant();
    if (confirm != "b") return;

    ticketService.Refund(ticketId);
    Console.WriteLine($"Bilet qaytarıldı. Sıra {ticket.Row}, yer {ticket.Seat} yenidən boşdur.");
}

void ShowSessionTickets()
{
    int sessionId = ReadInt("Seans Id: ");
    var tickets = ticketService.GetBySession(sessionId);
    if (tickets.Count == 0)
    {
        Console.WriteLine("Bu seansa bilet satılmayıb.");
        return;
    }

    Console.WriteLine($" {"Id",-4} {"Sıra",-5} {"Yer",-5} {"Müştəri",-18} {"Qiymət"}");
    foreach (var t in tickets)
        Console.WriteLine($" {t.Id,-4} {t.Row,-5} {t.Seat,-5} {t.CustomerName,-18} {t.Price.ToString("0.00", CultureInfo.InvariantCulture)} AZN");
}

// --- HESABATLAR ---
void ShowMovieRevenue()
{
    Console.WriteLine("----- FİLM ÜZRƏ GƏLİR -----");
    var rows = reportService.GetRevenueByMovie();
    Console.WriteLine($" {"Film",-20} {"Bilet",-7} {"Gəlir"}");
    foreach (var r in rows)
        Console.WriteLine($" {r.MovieTitle,-20} {r.TicketCount,-7} {r.Revenue.ToString("0.00", CultureInfo.InvariantCulture)} AZN");

    Console.WriteLine(" ------------------------------------");
    int totalCount = rows.Sum(r => r.TicketCount);
    decimal totalRev = rows.Sum(r => r.Revenue);
    Console.WriteLine($" {"CƏMİ",-20} {totalCount,-7} {totalRev.ToString("0.00", CultureInfo.InvariantCulture)} AZN");
}

void ShowSessionOccupancy()
{
    Console.WriteLine("----- SEANS DOLULUĞU -----");
    var rows = reportService.GetSessionOccupancy();
    if (rows.Count == 0)
    {
        Console.WriteLine("Seans yoxdur.");
        return;
    }

    foreach (var r in rows)
        Console.WriteLine($" {r.MovieTitle,-20} {r.StartTime:HH:mm}  Zal {r.Hall}  {r.SoldCount,2}/{r.Capacity}  {r.OccupancyPercent}%");
}

// --- KÖMƏKÇİLƏR ---
void RunSafe(Action action)
{
    try
    {
        action();
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Xəta: {ex.Message}");
    }
}

string ReadText(string label)
{
    Console.Write(label);
    return Console.ReadLine() ?? "";
}

int ReadInt(string label)
{
    while (true)
    {
        Console.Write(label);
        if (int.TryParse(Console.ReadLine(), out int value))
            return value;
        Console.WriteLine("Tam rəqəm daxil edin");
    }
}

decimal ReadDecimal(string label)
{
    while (true)
    {
        Console.Write(label);
        string text = (Console.ReadLine() ?? "").Replace(',', '.');
        if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
            return value;
        Console.WriteLine("Rəqəm daxil edin (məsələn 9.00)");
    }
}

DateTime ReadDateTime(string label)
{
    while (true)
    {
        Console.Write(label);
        string text = (Console.ReadLine() ?? "").Trim();
        if (DateTime.TryParseExact(text, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            return dt;
        Console.WriteLine("Tarix formatı səhvdir (nümunə: 20.12.2026 18:30)");
    }
}