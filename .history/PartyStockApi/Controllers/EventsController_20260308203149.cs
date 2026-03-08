using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartyStockApi.Data;
using PartyStockApi.Models;


[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EventsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Event>> CreateEvent(Event newEvent)
    {
        _context.Events.Add(newEvent);

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEvent), new { id = newEvent.Id }, newEvent);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Event>> GetEvent(int id)
    {
        var eventObj = await _context.Events.FindAsync(id);
        if (eventObj == null) return NotFound("Evente não encontrado.");

        return Ok(eventObj);
    }

    [HttpGet]
    public async Task<ActionResult<List<Event>>> GetEvents()
    {
        return await _context.Events.ToListAsync();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEvent(int id)
    {
        var eventObj = await _context.Events.FindAsync(id);

        if (eventObj == null) return NotFound("Evente não encontrado");

        _context.Events.Remove(eventObj);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // [HttpPatch("{id}")]
    // public async Task<ActionResult<Event>> UpdateEvent(int id, Event updatedEvent)
    // {
    //     var eventObj = await _context.Events.FindAsync(id);
    //     if(eventObj == null) return NotFound("Evente não encontrado");

    //     if(updatedEvent.Name != null) eventObj.Name = updatedEvent.Name;
    //     if(updatedEvent.Phone != null) eventObj.Phone = updatedEvent.Phone;
    //     if(updatedEvent.Notes != null) eventObj.Notes = updatedEvent.Notes;

    //     await _context.SaveChangesAsync(); 
        
    //     return Ok();
    // }
}