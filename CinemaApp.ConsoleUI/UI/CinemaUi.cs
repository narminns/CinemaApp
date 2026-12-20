using System.Globalization;
using CinemaApp.BLL.Dtos;
using CinemaApp.BLL.Services;
using Spectre.Console;

namespace CinemaApp.ConsoleUI.UI;

public class CinemaUi(
    MovieService movieService,
    SessionService sessionService,
    TicketService ticketService,
    ReportService reportService)
{
    public void Run()
    {
        string[] options = ["Filmlər", "Seanslar", "Bilet kassası", "Hesabatlar", "Çıxış"];

        while (true)
        {
            int idx = ShowMenu("Əsas menyu", "MENYU", options);
            if (idx == options.Length - 1)
            {
                AnsiConsole.Clear();
                AnsiConsole.MarkupLine("[grey]Proqramdan çıxılır. Uğurlu gün![/]");
                break;
            }

            switch (idx)
            {
                case 0: MoviesMenu(); break;
                case 1: SessionsMenu(); break;
                case 2: BoxOfficeMenu(); break;
                case 3: ReportsMenu(); break;
            }
        }
    }

    private int ShowMenu(string breadcrumb, string menuTitle, string[] options)
    {
        var movies = movieService.GetAll();
        var allSessions = sessionService.GetAll();
        var todaySessions = sessionService.GetToday();
        var revenues = reportService.GetRevenueByMovie();
        int totalTickets = revenues.Sum(r => r.TicketCount);
        decimal totalRevenue = revenues.Sum(r => r.Revenue);
        var nextSession = allSessions.FirstOrDefault(s => s.StartTime > DateTime.Now) ?? allSessions.LastOrDefault();

        int selected = 0;
        AnsiConsole.Clear();
        bool prevCursor = Console.CursorVisible;
        Console.CursorVisible = false;

        try
        {
            while (true)
            {
                Console.SetCursorPosition(0, 0);
                string liveBreadcrumb = $"{breadcrumb} › {options[selected]}";
                CinemaRenderer.DrawDashboard(
                    liveBreadcrumb,
                    menuTitle,
                    options,
                    selected,
                    movies.Count,
                    todaySessions.Count,
                    totalTickets,
                    totalRevenue,
                    nextSession);

                var pressed = ConsoleHelper.ReadKeyOrResize();
                if (pressed is null)
                {
                    // pəncərənin ölçüsü dəyişdi: təmizlə və yenidən çək
                    AnsiConsole.Clear();
                    continue;
                }

                switch (pressed.Value.Key)
                {
                    case ConsoleKey.UpArrow:
                        selected = (selected - 1 + options.Length) % options.Length;
                        break;
                    case ConsoleKey.DownArrow:
                        selected = (selected + 1) % options.Length;
                        break;
                    case ConsoleKey.Enter:
                        return selected;
                    case ConsoleKey.Escape:
                        return options.Length - 1;
                }
            }
        }
        finally
        {
            Console.CursorVisible = prevCursor;
        }
    }

    private static void RunScreen(string breadcrumb, Action action)
    {
        AnsiConsole.Clear();
        CinemaRenderer.DrawBanner(breadcrumb);
        ConsoleHelper.RunSafe(action);
        ConsoleHelper.Pause();
    }

    private void MoviesMenu()
    {
        string[] options = ["Siyahı", "Əlavə et", "Yenilə", "Sil", "Axtar", "Geri"];
        while (true)
        {
            int idx = ShowMenu("Əsas menyu › Filmlər", "FİLMLƏR", options);
            if (idx == options.Length - 1) return;

            switch (idx)
            {
                case 0: RunScreen("Əsas menyu › Filmlər › Siyahı", () => CinemaRenderer.PrintMovies(movieService.GetAll())); break;
                case 1: RunScreen("Əsas menyu › Filmlər › Əlavə et", AddMovie); break;
                case 2: RunScreen("Əsas menyu › Filmlər › Yenilə", UpdateMovie); break;
                case 3: RunScreen("Əsas menyu › Filmlər › Sil", DeleteMovie); break;
                case 4: RunScreen("Əsas menyu › Filmlər › Axtar", SearchMovies); break;
            }
        }
    }

    private void SessionsMenu()
    {
        string[] options = ["Siyahı", "Əlavə et", "Yenilə", "Sil", "Bugünkü seanslar", "Geri"];
        while (true)
        {
            int idx = ShowMenu("Əsas menyu › Seanslar", "SEANSLAR", options);
            if (idx == options.Length - 1) return;

            switch (idx)
            {
                case 0: RunScreen("Əsas menyu › Seanslar › Siyahı", () => CinemaRenderer.PrintSessions(sessionService.GetAll(), "SEANSLAR (vaxta görə)")); break;
                case 1: RunScreen("Əsas menyu › Seanslar › Əlavə et", AddSession); break;
                case 2: RunScreen("Əsas menyu › Seanslar › Yenilə", UpdateSession); break;
                case 3: RunScreen("Əsas menyu › Seanslar › Sil", DeleteSession); break;
                case 4: RunScreen("Əsas menyu › Seanslar › Bugünkü seanslar", () => CinemaRenderer.PrintSessions(sessionService.GetToday(), "BUGÜNKÜ SEANSLAR")); break;
            }
        }
    }

    private void BoxOfficeMenu()
    {
        string[] options = ["Oturacaq xəritəsi", "Bilet sat", "Bileti qaytar", "Seansın biletləri", "Geri"];
        while (true)
        {
            int idx = ShowMenu("Əsas menyu › Bilet kassası", "BİLET KASSASI", options);
            if (idx == options.Length - 1) return;

            switch (idx)
            {
                case 0: RunScreen("Əsas menyu › Bilet kassası › Oturacaq xəritəsi", ShowSeatMap); break;
                case 1: RunScreen("Əsas menyu › Bilet kassası › Bilet sat", SellTicket); break;
                case 2: RunScreen("Əsas menyu › Bilet kassası › Bileti qaytar", RefundTicket); break;
                case 3: RunScreen("Əsas menyu › Bilet kassası › Seansın biletləri", ShowSessionTickets); break;
            }
        }
    }

    private void ReportsMenu()
    {
        string[] options = ["Film üzrə gəlir", "Seans doluluğu", "Bugünkü seanslar", "Geri"];
        while (true)
        {
            int idx = ShowMenu("Əsas menyu › Hesabatlar", "HESABATLAR", options);
            if (idx == options.Length - 1) return;

            switch (idx)
            {
                case 0: RunScreen("Əsas menyu › Hesabatlar › Film üzrə gəlir", () => CinemaRenderer.PrintMovieRevenue(reportService.GetRevenueByMovie())); break;
                case 1: RunScreen("Əsas menyu › Hesabatlar › Seans doluluğu", () => CinemaRenderer.PrintSessionOccupancy(reportService.GetSessionOccupancy())); break;
                case 2: RunScreen("Əsas menyu › Hesabatlar › Bugünkü seanslar", () => CinemaRenderer.PrintSessions(sessionService.GetToday(), "BUGÜNKÜ SEANSLAR")); break;
            }
        }
    }

    // --- FİLMLƏR ---
    private void AddMovie()
    {
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        var dto = new MovieDto
        {
            Title = ConsoleHelper.ReadText("Ad: "),
            Genre = ConsoleHelper.ReadText("Janr: "),
            DurationMinutes = ConsoleHelper.ReadInt("Müddət (dəqiqə): "),
            AgeLimit = ConsoleHelper.ReadInt("Yaş həddi (0, 6, 12, 16, 18): ")
        };
        movieService.Add(dto);
        ConsoleHelper.ShowSuccess($"Film əlavə olundu: #{dto.Id} {dto.Title}");
    }

    private void UpdateMovie()
    {
        CinemaRenderer.PrintMovies(movieService.GetAll());
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        int id = ConsoleHelper.ReadInt("Film Id: ");
        var dto = movieService.GetById(id);
        ConsoleHelper.ShowInfo($"Hazırkı: {dto.Title} | {dto.Genre} | {dto.DurationMinutes} dəq | {CinemaRenderer.AgeLabel(dto.AgeLimit)}");

        dto.Title = ConsoleHelper.ReadText("Yeni ad: ");
        dto.Genre = ConsoleHelper.ReadText("Yeni janr: ");
        dto.DurationMinutes = ConsoleHelper.ReadInt("Yeni müddət (dəq): ");
        dto.AgeLimit = ConsoleHelper.ReadInt("Yeni yaş həddi (0, 6, 12, 16, 18): ");
        movieService.Update(dto);
        ConsoleHelper.ShowSuccess("Film yeniləndi.");
    }

    private void DeleteMovie()
    {
        CinemaRenderer.PrintMovies(movieService.GetAll());
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        int id = ConsoleHelper.ReadInt("Silinəcək film Id: ");
        movieService.Delete(id);
        ConsoleHelper.ShowSuccess("Film silindi.");
    }

    private void SearchMovies()
    {
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        string text = ConsoleHelper.ReadText("Axtarış sözü: ");
        CinemaRenderer.PrintMovies(movieService.Search(text));
    }

    // --- SEANSLAR ---
    private void AddSession()
    {
        CinemaRenderer.PrintMovies(movieService.GetAll());
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        var dto = new SessionDto
        {
            MovieId = ConsoleHelper.ReadInt("Film Id: "),
            Hall = ConsoleHelper.ReadInt("Zal (1-3): "),
            StartTime = ConsoleHelper.ReadDateTime("Başlama (gg.aa.iiii ss:dd): "),
            Price = ConsoleHelper.ReadDecimal("Qiymət: ")
        };
        sessionService.Add(dto);
        ConsoleHelper.ShowSuccess($"Seans əlavə olundu: #{dto.Id}");
    }

    private void UpdateSession()
    {
        CinemaRenderer.PrintSessions(sessionService.GetAll(), "MÖVCUD SEANSLAR");
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        int id = ConsoleHelper.ReadInt("Seans Id: ");
        var dto = sessionService.GetById(id);
        ConsoleHelper.ShowInfo($"Hazırkı: {dto.MovieTitle} | Zal {dto.Hall} | {dto.StartTime:dd.MM.yyyy HH:mm} | {dto.Price.ToString("0.00", CultureInfo.InvariantCulture)} AZN");

        CinemaRenderer.PrintMovies(movieService.GetAll());
        dto.MovieId = ConsoleHelper.ReadInt("Yeni film Id: ");
        dto.Hall = ConsoleHelper.ReadInt("Yeni zal (1-3): ");
        dto.StartTime = ConsoleHelper.ReadDateTime("Yeni başlama (gg.aa.iiii ss:dd): ");
        dto.Price = ConsoleHelper.ReadDecimal("Yeni qiymət: ");
        sessionService.Update(dto);
        ConsoleHelper.ShowSuccess("Seans yeniləndi.");
    }

    private void DeleteSession()
    {
        CinemaRenderer.PrintSessions(sessionService.GetAll(), "MÖVCUD SEANSLAR");
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        int id = ConsoleHelper.ReadInt("Silinəcək seans Id: ");
        sessionService.Delete(id);
        ConsoleHelper.ShowSuccess("Seans silindi.");
    }

    // --- KASSA ---
    private void ShowSeatMap() => SeatFlow(sell: false);

    private void SellTicket() => SeatFlow(sell: true);

    private void SeatFlow(bool sell)
    {
        CinemaRenderer.PrintSessions(sessionService.GetAll(), "SEANSLAR");
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        int sessionId = ConsoleHelper.ReadInt("Seans Id: ");
        var session = sessionService.GetById(sessionId);
        var tickets = ticketService.GetBySession(sessionId);

        var picked = PickSeats(session, tickets, sell);

        if (!sell) return;

        if (picked is null || picked.Count == 0)
        {
            AnsiConsole.Clear();
            ConsoleHelper.ShowInfo("Əməliyyat ləğv edildi.");
            return;
        }

        AnsiConsole.Clear();
        CinemaRenderer.DrawBanner("Əsas menyu › Bilet kassası › Bilet sat");

        string seatList = string.Join(", ", picked.Select(p => $"{CinemaRenderer.RowLetter(p.Row)}{p.Seat}"));
        decimal total = picked.Count * session.Price;
        ConsoleHelper.ShowInfo($"{session.MovieTitle} | Yerlər: {seatList} | Cəmi: {total.ToString("0.00", CultureInfo.InvariantCulture)} AZN");
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");

        string name = ConsoleHelper.ReadText("Müştərinin adı: ");
        int age = ConsoleHelper.ReadInt("Müştərinin yaşı: ");

        foreach (var (row, seat) in picked)
        {
            var sold = ticketService.Sell(sessionId, row, seat, name, age);
            AnsiConsole.WriteLine();
            CinemaRenderer.DrawTicketReceipt(sold);
        }
    }

    private static List<(int Row, int Seat)>? PickSeats(SessionDto session, List<TicketDto> tickets, bool selectable)
    {
        const int rows = 5;
        const int seats = 8;

        var taken = tickets.Select(t => (t.Row, t.Seat)).ToHashSet();
        var selected = new HashSet<(int Row, int Seat)>();
        int row = 1, seat = 1;
        string message = "";

        AnsiConsole.Clear();
        bool prevCursor = Console.CursorVisible;
        Console.CursorVisible = false;

        try
        {
            while (true)
            {
                Console.SetCursorPosition(0, 0);
                CinemaRenderer.DrawSeatPicker(session, taken, selected, row, seat, selectable, message);
                message = "";

                var pressed = ConsoleHelper.ReadKeyOrResize();
                if (pressed is null)
                {
                    // pəncərənin ölçüsü dəyişdi: təmizlə və yenidən çək
                    AnsiConsole.Clear();
                    continue;
                }

                switch (pressed.Value.Key)
                {
                    case ConsoleKey.LeftArrow:
                        if (seat > 1) seat--;
                        break;
                    case ConsoleKey.RightArrow:
                        if (seat < seats) seat++;
                        break;
                    case ConsoleKey.UpArrow:
                        if (row > 1) row--;
                        break;
                    case ConsoleKey.DownArrow:
                        if (row < rows) row++;
                        break;
                    case ConsoleKey.Spacebar:
                        {
                            if (!selectable) break;

                            if (taken.Contains((row, seat)))
                                message = "  Bu yer artıq satılıb.";
                            else if (!selected.Remove((row, seat)))
                                selected.Add((row, seat));
                            break;
                        }
                    case ConsoleKey.Enter:
                        {
                            if (!selectable) break;

                            if (selected.Count == 0)
                            {
                                message = "  Ən azı bir yer seçin (Space).";
                                break;
                            }

                            return selected.OrderBy(x => x.Row).ThenBy(x => x.Seat).ToList();
                        }
                    case ConsoleKey.Escape:
                        return null;
                }
            }
        }
        finally
        {
            Console.CursorVisible = prevCursor;
        }
    }

    private void RefundTicket()
    {
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        int ticketId = ConsoleHelper.ReadInt("Bilet Id: ");
        var ticket = ticketService.GetById(ticketId);
        ConsoleHelper.ShowInfo($"#{ticket.Id} | {ticket.MovieTitle} | {ticket.SessionStartTime:dd.MM.yyyy HH:mm} | Sıra {CinemaRenderer.RowLetter(ticket.Row)}, Yer {ticket.Seat}");
        string confirm = ConsoleHelper.ReadText("Qaytarılsın? (b/x): ").Trim().ToLowerInvariant();
        if (confirm != "b")
        {
            ConsoleHelper.ShowInfo("Əməliyyat ləğv edildi.");
            return;
        }

        ticketService.Refund(ticketId);
        ConsoleHelper.ShowSuccess($"Bilet qaytarıldı. Sıra {CinemaRenderer.RowLetter(ticket.Row)}, yer {ticket.Seat} yenidən boşdur.");
    }

    private void ShowSessionTickets()
    {
        CinemaRenderer.PrintSessions(sessionService.GetAll(), "SEANSLAR");
        ConsoleHelper.ShowInfo("Çıxmaq üçün istənilən vaxt Esc basın.");
        int sessionId = ConsoleHelper.ReadInt("Seans Id: ");
        var tickets = ticketService.GetBySession(sessionId);
        CinemaRenderer.PrintSessionTickets(tickets);
    }
}