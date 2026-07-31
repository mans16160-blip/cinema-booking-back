namespace CinemaBooking.Application.DTOs;

public class SalonDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string ScreenType { get; set; } = string.Empty;
    public int SeatCount { get; set; }
}

public class CreateSalonDto
{
    public string Name { get; set; } = string.Empty;
    public string ScreenType { get; set; } = "Standard"; // Standard | IMAX | ThreeD | FourDX
    // Seats are generated automatically from this grid — Rows x SeatsPerRow.
    // The first two rows are marked VIP and the last row Wheelchair, matching
    // the pattern used in the original seed script.
    public int Rows { get; set; }
    public int SeatsPerRow { get; set; }
}

public class UpdateSalonDto
{
    public string Name { get; set; } = string.Empty;
    public string ScreenType { get; set; } = "Standard";
}
