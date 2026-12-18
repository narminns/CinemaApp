using System.Text;
using CinemaApp.BLL;
using CinemaApp.BLL.Services;
using CinemaApp.ConsoleUI.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Console.Write("\x1b]11;#140A0D\x07");

// Saxlama yerini yalnız bu sətir seçir: StorageType.File və ya StorageType.InMemory
var storage = StorageType.File;

var movieService = new MovieService(storage);
var sessionService = new SessionService(storage);
var ticketService = new TicketService(storage);
var reportService = new ReportService(storage);

var ui = new CinemaUi(movieService, sessionService, ticketService, reportService);
ui.Run();

Console.Write("\x1b]111;\x07");