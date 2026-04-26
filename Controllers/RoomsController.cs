using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;


[ApiController]
[Route("api/[controller]")]

public class RoomsController : ControllerBase
{
    private static List<Rooms> roomlist = new List<Rooms>
    {
        new Rooms { Id = 1, Name = "Room 1", Capacity = 2, Price = 100, Description = "This is room 1" },
        new Rooms { Id = 2, Name = "Room 2", Capacity = 4, Price = 200, Description = "This is room 2" }
    };
    
    [HttpGet]
    public ActionResult<IEnumerable<Rooms>> GetAll()
    {
      return Ok(roomlist);
    }
    
    [HttpGet("{id:int}")]
    public ActionResult<Rooms> GetById(int id)
    {
        var room = roomlist.FirstOrDefault(b => b.Id == id);
       
        if (room == null)
            return NotFound();
        
        return Ok(room);
    }

    
}