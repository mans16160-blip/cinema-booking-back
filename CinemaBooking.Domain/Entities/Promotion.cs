namespace CinemaBooking.Domain.Entities;

public class Promotion
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal DiscountPercent { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly ValidTo { get; set; }
    public int? UsageLimit { get; set; }
    public int TimesUsed { get; set; }
}
