using System.ComponentModel.DataAnnotations;

namespace WebApplication1;

public enum ReservationStatus
{
    PLANNED, CONFIRMED, CANCELLED
}

public class Reservation
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    [Required]
    public String OrganizerName { get; set; }
    [Required]
    public string Topic { get; set; }
    public DateTime Date { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public ReservationStatus Status  { get; set; }
}