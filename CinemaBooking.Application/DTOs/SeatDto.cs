namespace CinemaBooking.Application.DTOs;

public class SeatDto
{
    public int Id { get; set; }
    public string RowLabel { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
    public string SeatType { get; set; } = string.Empty;
    public bool IsTaken { get; set; }
}

public class SeatMapDto
{
    public int ScreeningId { get; set; }
    public int SalonId { get; set; }
    public string SalonName { get; set; } = string.Empty;
    public List<SeatDto> Seats { get; set; } = new();
}
