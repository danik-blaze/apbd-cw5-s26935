using System.Collections.Concurrent;

namespace Zadanie5.Models;

public static class DataStore
{
    public static List<Room> Rooms { get; } = new();
    public static List<Reservation> Reservations { get; } = new();
    private static int _nextRoomId = 1;
    private static int _nextReservationId = 1;

    static DataStore()
    {
        // Inicjalizacja przykładowych sal (4-5)
        Rooms.Add(new Room { Id = _nextRoomId++, Name = "Aula 101", BuildingCode = "A", Floor = 1, Capacity = 60, HasProjector = true, IsActive = true });
        Rooms.Add(new Room { Id = _nextRoomId++, Name = "Lab 203", BuildingCode = "B", Floor = 2, Capacity = 20, HasProjector = true, IsActive = true });
        Rooms.Add(new Room { Id = _nextRoomId++, Name = "Sala 305", BuildingCode = "C", Floor = 3, Capacity = 12, HasProjector = false, IsActive = true });
        Rooms.Add(new Room { Id = _nextRoomId++, Name = "Konferencyjna", BuildingCode = "A", Floor = 0, Capacity = 30, HasProjector = true, IsActive = false });
        Rooms.Add(new Room { Id = _nextRoomId++, Name = "Sala 402", BuildingCode = "B", Floor = 4, Capacity = 8, HasProjector = false, IsActive = true });

        // Inicjalizacja przykładowych rezerwacji (4-6)
        var today = DateTime.Today;
        Reservations.Add(new Reservation { Id = _nextReservationId++, RoomId = 2, OrganizerName = "Jan Kowalski", Topic = "Warsztaty C#", Date = today.AddDays(2), StartTime = new TimeSpan(10,0,0), EndTime = new TimeSpan(12,0,0), Status = "confirmed" });
        Reservations.Add(new Reservation { Id = _nextReservationId++, RoomId = 3, OrganizerName = "Ewa Nowak", Topic = "Scrum", Date = today.AddDays(1), StartTime = new TimeSpan(14,0,0), EndTime = new TimeSpan(16,0,0), Status = "planned" });
        Reservations.Add(new Reservation { Id = _nextReservationId++, RoomId = 2, OrganizerName = "Anna Wiśniewska", Topic = "REST API", Date = today.AddDays(2), StartTime = new TimeSpan(13,0,0), EndTime = new TimeSpan(14,30,0), Status = "cancelled" });
        Reservations.Add(new Reservation { Id = _nextReservationId++, RoomId = 1, OrganizerName = "Piotr Zając", Topic = "Prezentacja projektu", Date = today.AddDays(3), StartTime = new TimeSpan(9,0,0), EndTime = new TimeSpan(10,30,0), Status = "confirmed" });
    }

    public static int GetNextRoomId() => _nextRoomId++;
    public static int GetNextReservationId() => _nextReservationId++;
}