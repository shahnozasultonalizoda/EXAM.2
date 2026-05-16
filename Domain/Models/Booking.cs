namespace Domain.Models;

public class Booking
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int WorkspaceId { get; set; }
    public DateTime BookingDate { get; set; }
    public TimeOnly  StartTime {get; set;}
    public TimeOnly  EndTime {get; set;}
    public decimal totalPrice { get; set; }
    public string? Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
