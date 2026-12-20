using System.Globalization;
using System.Text;
using Spectre.Console;

namespace CinemaApp.ConsoleUI.UI;

// Esc basılanda atılır, əməliyyat ləğv edilir
public class CancelledException : Exception
{
    public CancelledException() : base("Əməliyyat ləğv edildi.") { }
}

public static class ConsoleHelper
{
    public static void RunSafe(Action action)
    {
        try
        {
            action();
        }
        catch (CancelledException)
        {
            AnsiConsole.WriteLine();
            ShowInfo("Əməliyyat ləğv edildi.");
        }
        catch (ArgumentException ex)
        {
            ShowError(ex.Message);
        }
        catch (InvalidDataException ex)
        {
            ShowError($"Fayl formatı xətası: {ex.Message}");
        }
        catch (Exception ex)
        {
            ShowError($"Gözlənilməz xəta: {ex.Message}");
        }
    }

    public static void ShowSuccess(string message)
    {
        AnsiConsole.MarkupLine($"[bold green]✓[/] [green]{Markup.Escape(message)}[/]");
    }

    public static void ShowError(string message)
    {
        var panel = new Panel($"[red]{Markup.Escape(message)}[/]")
            .Header("[bold red] ✗ Xəta [/]")
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Red);
        AnsiConsole.Write(panel);
    }

    public static void ShowInfo(string message)
    {
        AnsiConsole.MarkupLine($"[grey]{Markup.Escape(message)}[/]");
    }

    public static void Pause()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Markup("[grey]Davam etmək üçün Enter basın...[/]");
        Console.ReadLine();
    }

    // Düymə gözləyir. Gözləyərkən pəncərənin ölçüsü dəyişsə null qaytarır
    // (çağıran tərəf ekranı yenidən çəkməlidir).
    public static ConsoleKeyInfo? ReadKeyOrResize()
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        while (true)
        {
            if (Console.KeyAvailable)
                return Console.ReadKey(true);

            if (Console.WindowWidth != width || Console.WindowHeight != height)
                return null;

            Thread.Sleep(50);
        }
    }

    // Esc basılsa CancelledException atır, Enter basılsa yazılan mətni qaytarır
    private static string ReadLineOrCancel()
    {
        var sb = new StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Escape)
                throw new CancelledException();

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return sb.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (sb.Length > 0)
                {
                    sb.Length--;
                    Console.Write("\b \b");
                }
                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                sb.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }
    }

    public static string ReadText(string label)
    {
        AnsiConsole.Markup($"[bold]{Markup.Escape(label)}[/]");
        return ReadLineOrCancel();
    }

    public static int ReadInt(string label)
    {
        while (true)
        {
            AnsiConsole.Markup($"[bold]{Markup.Escape(label)}[/]");
            string input = ReadLineOrCancel().Trim();
            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                return value;

            AnsiConsole.MarkupLine("[yellow]Tam rəqəm daxil edin (çıxmaq üçün Esc)[/]");
        }
    }

    public static decimal ReadDecimal(string label)
    {
        while (true)
        {
            AnsiConsole.Markup($"[bold]{Markup.Escape(label)}[/]");
            string text = ReadLineOrCancel().Trim().Replace(',', '.');
            if (decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out decimal value))
                return value;

            AnsiConsole.MarkupLine("[yellow]Rəqəm daxil edin, məsələn: 9.00 (çıxmaq üçün Esc)[/]");
        }
    }

    public static DateTime ReadDateTime(string label)
    {
        while (true)
        {
            AnsiConsole.Markup($"[bold]{Markup.Escape(label)}[/]");
            string text = ReadLineOrCancel().Trim();
            if (DateTime.TryParseExact(text, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                return dt;

            AnsiConsole.MarkupLine("[yellow]Tarix formatı səhvdir, nümunə: 20.12.2026 18:30 (çıxmaq üçün Esc)[/]");
        }
    }
}