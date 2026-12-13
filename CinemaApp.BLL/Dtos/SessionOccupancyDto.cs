namespace CinemaApp.BLL.Dtos;

public class SessionOccupancyDto
{
    public string MovieTitle { get; set; } = "";
    public DateTime StartTime { get; set; }
    public int Hall { get; set; }
    public int SoldCount { get; set; }
    public int Capacity { get; set; } = 40;
    public int OccupancyPercent => (int)Math.Round(SoldCount * 100.0 / Capacity);
}