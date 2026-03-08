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
    public async Task<ActionResult<Event>> CreateClient(Event newEvent)
    {
        _context.Clients.Add(newEvent);

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetEvents), new { id = newEvent.Id }, newEvent);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> GetClient(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null) return NotFound("Cliente não encontrado.");

        return Ok(client);
    }

    [HttpGet]
    public async Task<ActionResult<List<Client>>> GetClients()
    {
        return await _context.Clients.ToListAsync();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client == null) return NotFound("Cliente não encontrado");

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<Client>> UpdateClient(int id, Client updatedClient)
    {
        var client = await _context.Clients.FindAsync(id);
        if(client == null) return NotFound("Cliente não encontrado");

        if(updatedClient.Name != null) client.Name = updatedClient.Name;
        if(updatedClient.Phone != null) client.Phone = updatedClient.Phone;
        if(updatedClient.Notes != null) client.Notes = updatedClient.Notes;

        await _context.SaveChangesAsync(); 
        
        return Ok();
    }
}