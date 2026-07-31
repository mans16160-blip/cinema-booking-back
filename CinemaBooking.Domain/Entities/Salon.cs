using CinemaBooking.Domain.Enums;

namespace CinemaBooking.Domain.Entities;

public class Salon
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public ScreenType ScreenType { get; set; } = ScreenType.Standard;

    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
}
