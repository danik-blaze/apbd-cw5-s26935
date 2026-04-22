using Microsoft.AspNetCore.Mvc;
using Zadanie5.Models;

namespace Zadanie5.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationsController : ControllerBase
{
    // GET /api/reservations?date=...&status=...&roomId=...
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetReservations(
        [FromQuery] DateTime? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var query = DataStore.Reservations.AsEnumerable();

        if (date.HasValue)
            query = query.Where(r => r.Date.Date == date.Value.Date);
        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    // GET /api/reservations/{id}
    [HttpGet("{id}")]
    public ActionResult<Reservation> GetReservation(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();
        return Ok(reservation);
    }

    // POST /api/reservations
    [HttpPost]
    public ActionResult<Reservation> CreateReservation([FromBody] Reservation reservation)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return BadRequest("Room does not exist.");

        if (!room.IsActive)
            return Conflict("Room is inactive, cannot create reservation.");

        bool conflict = DataStore.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date.Date == reservation.Date.Date &&
            r.Status != "cancelled" &&
            !(reservation.EndTime <= r.StartTime || reservation.StartTime >= r.EndTime));

        if (conflict)
            return Conflict("Time slot conflicts with an existing reservation.");

        reservation.Id = DataStore.GetNextReservationId();
        DataStore.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
    }

    // PUT /api/reservations/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updatedReservation)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing == null)
            return NotFound();

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room == null)
            return BadRequest("Room does not exist.");
        if (!room.IsActive)
            return Conflict("Room is inactive.");

        bool conflict = DataStore.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId &&
            r.Date.Date == updatedReservation.Date.Date &&
            r.Status != "cancelled" &&
            !(updatedReservation.EndTime <= r.StartTime || updatedReservation.StartTime >= r.EndTime));

        if (conflict)
            return Conflict("Time slot conflicts with another reservation.");

        existing.RoomId = updatedReservation.RoomId;
        existing.OrganizerName = updatedReservation.OrganizerName;
        existing.Topic = updatedReservation.Topic;
        existing.Date = updatedReservation.Date;
        existing.StartTime = updatedReservation.StartTime;
        existing.EndTime = updatedReservation.EndTime;
        existing.Status = updatedReservation.Status;

        return Ok(existing);
    }

    // DELETE /api/reservations/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        DataStore.Reservations.Remove(reservation);
        return NoContent();
    }
}