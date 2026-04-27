namespace WebApplication1;

public class DataStorage
{
    public static List<Rooms> Rooms { get; set; } = new List<Rooms>();
    public static List<Reservation> Reservations { get; set; } = new List<Reservation>();
    
    static DataStorage()
    {
        SeedData();
    }

    private static void SeedData()
    {
        Rooms.Add(new Rooms { Id = 1, Name = "Sala A1", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true });
        Rooms.Add(new Rooms { Id = 2, Name = "Lab 105", BuildingCode = "B", Floor = 1, Capacity = 15, HasProjector = true, IsActive = true });
        Rooms.Add(new Rooms { Id = 3, Name = "Audytorium", BuildingCode = "A", Floor = 0, Capacity = 100, HasProjector = true, IsActive = true });
        Rooms.Add(new Rooms { Id = 4, Name = "Mała Sala", BuildingCode = "C", Floor = 3, Capacity = 5, HasProjector = false, IsActive = true });
        Rooms.Add(new Rooms { Id = 5, Name = "Sala Remontowa", BuildingCode = "B", Floor = 2, Capacity = 10, HasProjector = false, IsActive = false });
        Rooms.Add(new Rooms { Id = 6, Name = "Sala Zabaw", BuildingCode = "A", Floor = 2, Capacity = 30, HasProjector = true, IsActive = true });

        // 2. Inicjalizacja Rezerwacji (zgodnie z wymaganiem: min. 4-6 rezerwacji)
        Reservations.Add(new Reservation 
        { 
            Id = 1, 
            RoomId = 1, 
            OrganizerName = "Jan Kowalski", 
            Topic = "Spotkanie Zarządu", 
            Date = new DateTime(2026, 05, 10), 
            StartTime = new DateTime(2026, 05, 10, 10, 0, 0), 
            EndTime = new DateTime(2026, 05, 10, 12, 0, 0), 
            Status = ReservationStatus.CONFIRMED 
        });

        // Dodaj tutaj jeszcze 3-4 przykładowe rezerwacje...
    }
}