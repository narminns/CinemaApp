using System.Globalization;
using System.Text;
using CinemaApp.BLL.Dtos;
using Spectre.Console;
using Spectre.Console.Rendering;

namespace CinemaApp.ConsoleUI.UI;

public static class CinemaRenderer
{
    private static readonly Color CardBorder = new(65, 45, 50);
    private static readonly Color CrimsonBorder = new(200, 16, 46);

    // Oturacaq rəngləri
    private const string SeatEmptyBorder = "#5A4A4F";   // boş yer: yalnız çərçivə
    private const string SeatSoldFill = "#E01B3C";      // SATILMIŞ: qırmızı
    private const string SeatSelectedFill = "#FFC83D";  // SEÇİLMİŞ: sarı
    private const string SeatCursorBorder = "#FFFFFF";  // kursor: yalnız boş yerdə ağ çərçivə

    public static char RowLetter(int row) => (char)('A' + row - 1);

    // Yaş həddi 3-dən kiçikdirsə (məsələn 0) 3+ göstərir
    public static string AgeLabel(int age) => $"{(age < 3 ? 3 : age)}+";

    public static void DrawBanner(string breadcrumb)
    {
        int innerWidth = Math.Max(60, AnsiConsole.Profile.Width - 2);
        string brand = "C I N E M A   A P P";
        int padLeft = Math.Max(0, (innerWidth - brand.Length) / 2);

        string topRow = new string(' ', innerWidth);
        string titleRow = (new string(' ', padLeft) + brand).PadRight(innerWidth);
        string crumbText = $"  {breadcrumb}";
        if (crumbText.Length > innerWidth) crumbText = crumbText[..innerWidth];
        string crumbRow = crumbText.PadRight(innerWidth);

        var banner = new Panel(
            $"[white on #C8102E]{topRow}[/]\n" +
            $"[bold white on #C8102E]{titleRow}[/]\n" +
            $"[#FFD6DC on #C8102E]{Markup.Escape(crumbRow)}[/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(CrimsonBorder)
            .Padding(0, 0)
            .Expand();

        AnsiConsole.Write(banner);
        AnsiConsole.WriteLine();
    }

    public static void DrawDashboard(
        string breadcrumb,
        string menuTitle,
        string[] options,
        int selectedIndex,
        int movieCount,
        int todaySessionsCount,
        int totalTicketsSold,
        decimal totalRevenue,
        SessionDto? nextSession)
    {
        DrawBanner(breadcrumb);

        var cards = new Grid().Expand();
        cards.AddColumn();
        cards.AddColumn();
        cards.AddColumn();
        cards.AddColumn();

        cards.AddRow(
            StatCard("FİLMLƏR", $"[bold white]{movieCount}[/]"),
            StatCard("BUGÜNKÜ SEANSLAR", $"[bold white]{todaySessionsCount}[/]"),
            StatCard("SATILMIŞ BİLET", $"[bold green]{totalTicketsSold}[/]"),
            StatCard("ÜMUMİ GƏLİR", $"[bold yellow]{totalRevenue.ToString("0.00", CultureInfo.InvariantCulture)} AZN[/]"));

        AnsiConsole.Write(cards);
        AnsiConsole.WriteLine();

        int barWidth = Math.Max(34, (AnsiConsole.Profile.Width / 2) - 4);
        var menuSb = new StringBuilder();
        menuSb.AppendLine($"[bold yellow]{Markup.Escape(menuTitle)}[/]");
        menuSb.AppendLine();

        for (int i = 0; i < options.Length; i++)
        {
            if (i == selectedIndex)
            {
                string line = $"  › {options[i]}".PadRight(barWidth);
                menuSb.AppendLine($"[bold white on #C8102E]{Markup.Escape(line)}[/]");
            }
            else
            {
                string line = $"    {options[i]}".PadRight(barWidth);
                menuSb.AppendLine($"[silver]{Markup.Escape(line)}[/]");
            }
        }

        string infoContent;
        if (nextSession != null)
        {
            int freeSeats = 40 - nextSession.SoldCount;
            infoContent =
                $"[grey]Növbəti seans[/]\n\n" +
                $"[bold white]{Markup.Escape(nextSession.MovieTitle)}[/]\n\n" +
                $"[silver]{nextSession.StartTime:dd.MM HH:mm} · Zal {nextSession.Hall}[/]\n" +
                $"[silver]Qalan yer: [bold green]{freeSeats}[/]/40[/]";
        }
        else
        {
            infoContent =
                $"[grey]Növbəti seans[/]\n\n" +
                $"[silver]Hələ aktiv seans yoxdur[/]\n\n" +
                $"[grey]Seanslar bölməsindən əlavə edin[/]";
        }

        var infoCard = new Panel(infoContent)
            .Border(BoxBorder.Rounded)
            .BorderColor(CardBorder)
            .Padding(2, 1)
            .Expand();

        var body = new Grid().Expand();
        body.AddColumn(new GridColumn().PadRight(3));
        body.AddColumn();
        body.AddRow(new Markup(menuSb.ToString()), infoCard);

        AnsiConsole.Write(body);
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Markup("[grey]↑↓ hərəkət  ·  Enter seç  ·  Esc geri[/]").Centered());
    }

    private static Panel StatCard(string label, string valueMarkup) =>
        new Panel($"[grey]{label}[/]\n\n  {valueMarkup}")
            .Border(BoxBorder.Rounded)
            .BorderColor(CardBorder)
            .Padding(2, 1)
            .Expand();

    public static void PrintMovies(List<MovieDto> movies)
    {
        if (movies.Count == 0)
        {
            ConsoleHelper.ShowInfo("Film tapılmadı.");
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(CardBorder)
            .Title("[bold yellow]FİLMLƏR SİYAHISI[/]")
            .Expand();

        table.AddColumn("[bold]Id[/]");
        table.AddColumn("[bold]Ad[/]");
        table.AddColumn("[bold]Janr[/]");
        table.AddColumn(new TableColumn("[bold]Müddət[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]Yaş[/]").Centered());

        foreach (var m in movies)
        {
            string ageColor = m.AgeLimit >= 16 ? "red" : m.AgeLimit >= 12 ? "yellow" : "green";
            table.AddRow(
                $"[cyan]{m.Id}[/]",
                Markup.Escape(m.Title),
                Markup.Escape(m.Genre),
                $"{m.DurationMinutes} dəq",
                $"[{ageColor}]{AgeLabel(m.AgeLimit)}[/]");
        }

        AnsiConsole.Write(table);
    }

    public static void PrintSessions(List<SessionDto> sessions, string title)
    {
        if (sessions.Count == 0)
        {
            AnsiConsole.MarkupLine($"[bold yellow]{Markup.Escape(title)}[/]");
            ConsoleHelper.ShowInfo("Seans tapılmadı.");
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(CardBorder)
            .Title($"[bold yellow]{Markup.Escape(title)}[/]")
            .Expand();

        table.AddColumn("[bold]Id[/]");
        table.AddColumn("[bold]Film[/]");
        table.AddColumn(new TableColumn("[bold]Zal[/]").Centered());
        table.AddColumn("[bold]Vaxt[/]");
        table.AddColumn(new TableColumn("[bold]Qiymət[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]Yer[/]").RightAligned());

        foreach (var s in sessions)
        {
            string time = $"{s.StartTime:dd.MM HH:mm}–{s.EndTime:HH:mm}";
            string price = $"{s.Price.ToString("0.00", CultureInfo.InvariantCulture)} AZN";
            string seatsColor = s.SoldCount >= 35 ? "red" : s.SoldCount >= 15 ? "yellow" : "green";

            table.AddRow(
                $"[cyan]{s.Id}[/]",
                Markup.Escape(s.MovieTitle),
                $"Zal {s.Hall}",
                time,
                price,
                $"[{seatsColor}]{s.SoldCount}/40[/]");
        }

        AnsiConsole.Write(table);
    }

    // ---------- OTURACAQ XƏRİTƏSİ ----------

    // Bir oturacaq: 3 sətir, 7 simvol eni.
    // fill == null -> boş yer (yalnız çərçivə; kursor olanda ağ çərçivə)
    // fill != null -> içi tam dolu yer (qırmızı = satılmış, sarı = seçilmiş)
    //                 kursor olsa belə heç bir ağ xətt çəkilmir
    private static IRenderable SeatBox(string? fill, bool cursor)
    {
        // Boş yer
        if (fill == null)
        {
            string b = cursor ? SeatCursorBorder : SeatEmptyBorder;
            return new Markup(
                $"[{b}]╭─────╮[/]\n" +
                $"[{b}]│[/]     [{b}]│[/]\n" +
                $"[{b}]╰─────╯[/]");
        }

        // Dolu yer (kursor olub-olmamasından asılı olmayaraq eyni görünür)
        return new Markup(
            $"[{fill}]▄▄▄▄▄▄▄[/]\n" +
            $"[{fill}]███████[/]\n" +
            $"[{fill}]▀▀▀▀▀▀▀[/]");
    }

    public static void DrawSeatPicker(
        SessionDto session,
        HashSet<(int Row, int Seat)> taken,
        HashSet<(int Row, int Seat)> selected,
        int cursorRow,
        int cursorSeat,
        bool selectable,
        string message)
    {
        const int rows = 5;
        const int seats = 8;

        var grid = new Grid();
        grid.AddColumn(new GridColumn().NoWrap().PadRight(1));
        for (int s = 1; s <= seats; s++)
            grid.AddColumn(new GridColumn().NoWrap().PadRight(1).Centered());

        var header = new List<IRenderable> { new Markup(" ") };
        for (int s = 1; s <= seats; s++)
            header.Add(new Markup($"[grey]{s}[/]"));
        grid.AddRow(header.ToArray());

        for (int r = 1; r <= rows; r++)
        {
            var cells = new List<IRenderable>
            {
                new Markup($"\n[bold grey]{RowLetter(r)}[/]\n")
            };

            for (int s = 1; s <= seats; s++)
            {
                bool isCursor = selectable && r == cursorRow && s == cursorSeat;
                bool isTaken = taken.Contains((r, s));
                bool isSelected = selected.Contains((r, s));

                if (isTaken)
                    cells.Add(SeatBox(SeatSoldFill, isCursor));       // satılmış -> qırmızı
                else if (isSelected)
                    cells.Add(SeatBox(SeatSelectedFill, isCursor));   // seçilmiş -> sarı
                else
                    cells.Add(SeatBox(null, isCursor));               // boş
            }

            grid.AddRow(cells.ToArray());
        }

        string legend =
            $"  [{SeatEmptyBorder}]□[/] Boş        [{SeatSelectedFill}]■[/] Seçilmiş        [{SeatSoldFill}]■[/] Satılmış";

        var left = new Rows(
            new Markup("[grey]EKRAN[/]").Centered(),
            new Markup($"[#E0B33A]{new string('━', 44)}[/]").Centered(),
            grid,
            new Markup(legend));

        string seatsText;
        string priceText;
        string totalText;

        if (selectable)
        {
            var ordered = selected.OrderBy(x => x.Row).ThenBy(x => x.Seat).ToList();
            seatsText = ordered.Count == 0
                ? "[grey]—[/]"
                : $"[bold white]{string.Join(", ", ordered.Select(x => $"{RowLetter(x.Row)}{x.Seat}"))}[/]";

            string unit = session.Price.ToString("0.00", CultureInfo.InvariantCulture);
            priceText = $"{ordered.Count} × {unit} AZN";
            totalText = $"[bold yellow]{(ordered.Count * session.Price).ToString("0.00", CultureInfo.InvariantCulture)} AZN[/]";
        }
        else
        {
            seatsText = $"[bold white]{taken.Count}[/] satılıb";
            priceText = $"{session.Price.ToString("0.00", CultureInfo.InvariantCulture)} AZN";
            totalText = $"[bold green]{40 - taken.Count}/40[/] boş";
        }

        string selectedLabel = selectable ? "Seçilmiş yerlər" : "Doluluq";
        string priceLabel = selectable ? "Bilet qiyməti" : "Bir bilet";
        string totalLabel = selectable ? "Cəmi" : "Boş yer";

        string info =
            $"[bold white]{Markup.Escape(session.MovieTitle)}[/]\n" +
            $"[grey]Zal {session.Hall} · {session.StartTime:dd.MM.yyyy} · {session.StartTime:HH:mm} · [/][red]{AgeLabel(session.AgeLimit)}[/]\n\n" +
            $"[grey]{selectedLabel}[/]\n{seatsText}\n\n" +
            $"[grey]{priceLabel}[/]\n{priceText}\n\n" +
            $"[grey]{totalLabel}[/]\n{totalText}";

        var infoCard = new Panel(info)
        {
            Height = 19
        }
            .Border(BoxBorder.Rounded)
            .BorderColor(CardBorder)
            .Padding(2, 1)
            .Expand();

        var body = new Grid().Expand();
        body.AddColumn(new GridColumn().NoWrap().PadRight(3));
        body.AddColumn();
        body.AddRow(left, infoCard);

        string crumb = selectable
            ? "Əsas menyu › Bilet kassası › Bilet sat"
            : "Əsas menyu › Bilet kassası › Oturacaq xəritəsi";

        DrawBanner(crumb);
        AnsiConsole.Write(body);

        int width = Math.Max(20, AnsiConsole.Profile.Width - 1);
        AnsiConsole.Markup($"[yellow]{Markup.Escape(message).PadRight(width)}[/]");
        AnsiConsole.WriteLine();

        string footer = selectable
            ? "[grey]←↑↓→ hərəkət  ·  Space seç  ·  Enter təsdiqlə  ·  Esc geri[/]"
            : "[grey]Baxış rejimi  ·  Esc geri[/]";
        AnsiConsole.Write(new Markup(footer).Centered());
    }

    public static void DrawTicketReceipt(TicketDto ticket)
    {
        string body =
            $"[bold]Bilet №:[/]    [cyan]#{ticket.Id}[/]\n" +
            $"[bold]Film:[/]       {Markup.Escape(ticket.MovieTitle)}\n" +
            $"[bold]Tarix:[/]      {ticket.SessionStartTime:dd.MM.yyyy HH:mm}\n" +
            $"[bold]Zal / Yer:[/]  Zal {ticket.Hall} · Sıra {RowLetter(ticket.Row)}, Yer {ticket.Seat}\n" +
            $"[bold]Müştəri:[/]    {Markup.Escape(ticket.CustomerName)}\n" +
            $"[bold]Qiymət:[/]     [bold yellow]{ticket.Price.ToString("0.00", CultureInfo.InvariantCulture)} AZN[/]";

        var panel = new Panel(body)
            .Header("[bold green] ✓ BİLET ÇEKİ [/]")
            .Border(BoxBorder.Double)
            .BorderColor(Color.Green)
            .Padding(2, 1);

        AnsiConsole.Write(panel);
    }

    public static void PrintSessionTickets(List<TicketDto> tickets)
    {
        if (tickets.Count == 0)
        {
            ConsoleHelper.ShowInfo("Bu seansa bilet satılmayıb.");
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(CardBorder)
            .Title("[bold yellow]SEANSIN BİLETLƏRİ[/]")
            .Expand();

        table.AddColumn("[bold]Id[/]");
        table.AddColumn(new TableColumn("[bold]Sıra[/]").Centered());
        table.AddColumn(new TableColumn("[bold]Yer[/]").Centered());
        table.AddColumn("[bold]Müştəri[/]");
        table.AddColumn(new TableColumn("[bold]Qiymət[/]").RightAligned());

        foreach (var t in tickets)
        {
            table.AddRow(
                $"[cyan]{t.Id}[/]",
                RowLetter(t.Row).ToString(),
                t.Seat.ToString(CultureInfo.InvariantCulture),
                Markup.Escape(t.CustomerName),
                $"{t.Price.ToString("0.00", CultureInfo.InvariantCulture)} AZN");
        }

        AnsiConsole.Write(table);
    }

    public static void PrintMovieRevenue(List<MovieRevenueDto> rows)
    {
        if (rows.Count == 0)
        {
            ConsoleHelper.ShowInfo("Film tapılmadı.");
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(CardBorder)
            .Title("[bold yellow]FİLM ÜZRƏ GƏLİR HESABATI[/]")
            .Expand();

        table.AddColumn("[bold]Film[/]");
        table.AddColumn(new TableColumn("[bold]Satılmış bilet[/]").RightAligned());
        table.AddColumn(new TableColumn("[bold]Gəlir[/]").RightAligned());

        foreach (var r in rows)
        {
            table.AddRow(
                Markup.Escape(r.MovieTitle),
                r.TicketCount.ToString(CultureInfo.InvariantCulture),
                $"{r.Revenue.ToString("0.00", CultureInfo.InvariantCulture)} AZN");
        }

        int totalCount = rows.Sum(r => r.TicketCount);
        decimal totalRev = rows.Sum(r => r.Revenue);

        table.AddEmptyRow();
        table.AddRow(
            "[bold yellow]CƏMİ[/]",
            $"[bold yellow]{totalCount}[/]",
            $"[bold yellow]{totalRev.ToString("0.00", CultureInfo.InvariantCulture)} AZN[/]");

        AnsiConsole.Write(table);

        if (totalRev > 0)
        {
            AnsiConsole.WriteLine();
            var chart = new BarChart()
                .Width(60)
                .Label("[bold yellow]Gəlir qrafiki (AZN)[/]")
                .CenterLabel();

            Color[] palette = [Color.Red, Color.Yellow, Color.Aqua, Color.Green, Color.Magenta1];
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].Revenue > 0)
                    chart.AddItem(Markup.Escape(rows[i].MovieTitle), (double)rows[i].Revenue, palette[i % palette.Length]);
            }

            AnsiConsole.Write(chart);
        }
    }

    public static void PrintSessionOccupancy(List<SessionOccupancyDto> rows)
    {
        if (rows.Count == 0)
        {
            ConsoleHelper.ShowInfo("Seans yoxdur.");
            return;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(CardBorder)
            .Title("[bold yellow]SEANS DOLULUĞU[/]")
            .Expand();

        table.AddColumn("[bold]Film[/]");
        table.AddColumn("[bold]Tarix / Saat[/]");
        table.AddColumn(new TableColumn("[bold]Zal[/]").Centered());
        table.AddColumn(new TableColumn("[bold]Yer[/]").RightAligned());
        table.AddColumn("[bold]Doluluq[/]");

        foreach (var r in rows)
        {
            string pctColor = r.OccupancyPercent >= 50 ? "green" : r.OccupancyPercent > 0 ? "yellow" : "red";
            int filledBlocks = (int)Math.Round(r.OccupancyPercent / 10.0);
            string bar = new string('█', filledBlocks) + new string('░', 10 - filledBlocks);

            table.AddRow(
                Markup.Escape(r.MovieTitle),
                r.StartTime.ToString("dd.MM HH:mm", CultureInfo.InvariantCulture),
                $"Zal {r.Hall}",
                $"{r.SoldCount}/{r.Capacity}",
                $"[{pctColor}]{bar} {r.OccupancyPercent}%[/]");
        }

        AnsiConsole.Write(table);
    }
}