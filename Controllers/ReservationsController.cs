using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateTime? date,
        [FromQuery] ReservationStatus? status,
        [FromQuery] int? roomId
        )
    {
       var query = DataStorage.Reservations.AsQueryable();

       if (date.HasValue)
       {
           query = query.Where(r => r.Date == date.Value);
       }

       if (status.HasValue)
       {
           query = query.Where(r => r.Status == status.Value);
       }
       if (roomId.HasValue)
        {
            query = query.Where(r => r.RoomId == roomId.Value);
        }
        
        return Ok(query.ToList());
    }
    
    [HttpGet ("{id:int}")]
    public ActionResult<IEnumerable<Reservation>> GetById(int id)
    {
        var reservations = DataStorage.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservations == null)
        {
            return NotFound();
        }
        
        return Ok(reservations);
    }

    [HttpPost]
    public ActionResult<Reservation> Create(Reservation newReservation)
    {
        
        var room = DataStorage.Rooms.FirstOrDefault(r => r.Id == newReservation.RoomId);
        
        if (room == null)
        {
            return NotFound("Sala o podanym ID nie istnieje.");
        }
        if (!room.IsActive)
        {
            return BadRequest("Nie można zarezerwować nieaktywnej sali."); // Status 400
        }
        if (newReservation.EndTime <= newReservation.StartTime)
        {
            return BadRequest("Godzina zakończenia musi być późniejsza niż rozpoczęcia.");
        }
        
        bool isOverlapping = DataStorage.Reservations.Any(r => 
            r.RoomId == newReservation.RoomId && 
            r.Date.Date == newReservation.Date.Date &&
            r.Status != ReservationStatus.CANCELLED && 
            newReservation.StartTime < r.EndTime && 
            r.StartTime < newReservation.EndTime);
        
        if (isOverlapping)
        {
            return Conflict("Sala jest już zarezerwowana w tym terminie."); // Status 409
        }
        
        int nextReservation = DataStorage.Reservations.Any() ? DataStorage.Reservations.Max(r => r.Id) + 1 : 1;
        
        newReservation.Id = nextReservation;
        DataStorage.Reservations.Add(newReservation);
        return CreatedAtAction(nameof(GetById), new { id = newReservation.Id }, newReservation);

    }

    [HttpPut("{id:int}")]
    IActionResult Update (int id, Reservation updateReservation)
    {
        var existingReservation = DataStorage.Reservations.FirstOrDefault(r => r.Id == id);
        
        if (existingReservation == null)
        {
            return NotFound();
            
        }
        existingReservation.OrganizerName = updateReservation.OrganizerName;
        existingReservation.Topic = updateReservation.Topic;
        existingReservation.Date = updateReservation.Date;
        existingReservation.StartTime = updateReservation.StartTime;
        existingReservation.EndTime = updateReservation.EndTime;
        existingReservation.Status = updateReservation.Status;
        return Ok(existingReservation);
        
    }

    [HttpDelete("{id:int")]
    IActionResult Delete(int id)
    {
        var reservationToDelete = DataStorage.Reservations.FirstOrDefault(r => r.Id == id);
        var hasReservations = DataStorage.Reservations.Any(res => res.RoomId == id);
        
        if (reservationToDelete == null)
        {
            return NotFound();
        }
        if (hasReservations)
        {
            return Conflict("Nie można usunąć sali, która posiada rezerwacje.");
        }
        
        DataStorage.Reservations.Remove(reservationToDelete);
        return NoContent();
    }
    
}