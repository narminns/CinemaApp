namespace CinemaApp.BLL.Dtos;

public class MovieRevenueDto
{
    public string MovieTitle { get; set; } = "";
    public int TicketCount { get; set; }
    public decimal Revenue { get; set; }
}