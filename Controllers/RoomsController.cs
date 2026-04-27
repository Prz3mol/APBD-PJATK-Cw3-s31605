using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;


[ApiController]
[Route("api/[controller]")]

public class RoomsController : ControllerBase
{
    
    [HttpGet]
    public ActionResult<IEnumerable<Rooms>> GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery]bool? activeOnly
        )
    {
      
        var query = DataStorage.Rooms.AsQueryable();

        if (minCapacity.HasValue)
        {
            query = query.Where(r => r.Capacity >= minCapacity.Value);
        }

        if (hasProjector.HasValue)
        {
            query = query.Where(r => r.HasProjector == hasProjector.Value);
        }

        if (activeOnly.HasValue)
        {
            query = query.Where(r => r.IsActive == activeOnly.Value);
        }
        
        return Ok(query.ToList());
        
      
    }
    
    [HttpGet("{id:int}")]
    public ActionResult<Rooms> GetById(int id)
    {
        var room = DataStorage.Rooms.Find(r => r.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        return Ok(room);
    }
    
    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Rooms>> GetByBuilding(string buildingCode)
    {
        return Ok(DataStorage.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList()
        );
    }
    
    
    [HttpPost]
    public ActionResult<Rooms> Create(Rooms newRoom)
    {
        int nextId = DataStorage.Rooms.Any() ? DataStorage.Rooms.Max(r => r.Id) + 1 : 1;
        
        
        
        newRoom.Id = nextId;
        DataStorage.Rooms.Add(newRoom);
        return CreatedAtAction(nameof(GetById), new { id = newRoom.Id }, newRoom);
    }

    [HttpPut ("{id:int}")]
    public IActionResult Update(int id, Rooms updatedRoom)
    {
        var existingRoom = DataStorage.Rooms.FirstOrDefault(r => r.Id == id);

        if (existingRoom == null)
        {
            return NotFound();
        }
        
        existingRoom.Name = updatedRoom.Name;
        existingRoom.BuildingCode = updatedRoom.BuildingCode;
        existingRoom.Floor = updatedRoom.Floor;
        existingRoom.Capacity = updatedRoom.Capacity;
        existingRoom.HasProjector = updatedRoom.HasProjector;
        existingRoom.IsActive = updatedRoom.IsActive;
        
        return Ok(existingRoom);
    }
    
    [HttpDelete ("{id:int}")]
    public IActionResult Delete(int id)
    {
        var roomToDelete = DataStorage.Rooms.FirstOrDefault(r => r.Id == id);
        if (roomToDelete == null)
        {
            return NotFound();
        }
        
        DataStorage.Rooms.Remove(roomToDelete);
        return NoContent();
    }
    
}