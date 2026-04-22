using Microsoft.AspNetCore.Mvc;
using Zadanie5.Models;

namespace Zadanie5.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    // GET /api/rooms?minCapacity=...&hasProjector=...&activeOnly=...
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetRooms(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var query = DataStore.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
            query = query.Where(r => r.Capacity >= minCapacity.Value);
        if (hasProjector.HasValue)
            query = query.Where(r => r.HasProjector == hasProjector.Value);
        if (activeOnly.HasValue && activeOnly.Value)
            query = query.Where(r => r.IsActive);

        return Ok(query.ToList());
    }

    // GET /api/rooms/{id}
    [HttpGet("{id}")]
    public ActionResult<Room> GetRoom(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();
        return Ok(room);
    }

    // GET /api/rooms/building/{buildingCode}
    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetRoomsByBuilding(string buildingCode)
    {
        var rooms = DataStore.Rooms.Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(rooms);
    }

    // POST /api/rooms
    [HttpPost]
    public ActionResult<Room> CreateRoom([FromBody] Room room)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        room.Id = DataStore.GetNextRoomId();
        DataStore.Rooms.Add(room);
        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
    }

    // PUT /api/rooms/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, [FromBody] Room updatedRoom)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existing = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing == null)
            return NotFound();

        existing.Name = updatedRoom.Name;
        existing.BuildingCode = updatedRoom.BuildingCode;
        existing.Floor = updatedRoom.Floor;
        existing.Capacity = updatedRoom.Capacity;
        existing.HasProjector = updatedRoom.HasProjector;
        existing.IsActive = updatedRoom.IsActive;

        return Ok(existing);
    }

    // DELETE /api/rooms/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();

        var today = DateTime.Today;
        var futureReservations = DataStore.Reservations.Any(r => r.RoomId == id && r.Date >= today);
        if (futureReservations)
            return Conflict("Cannot delete room with future reservations.");

        DataStore.Rooms.Remove(room);
        return NoContent();
    }
}