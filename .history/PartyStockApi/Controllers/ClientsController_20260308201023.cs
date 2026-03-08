using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PartyStockApi.Data;
using PartyStockApi.Models;


[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public ActionResult<Client> CreateClient(Client client)
    {
        _context.Clients.Add(client);

        _context.SaveChanges();

        return CreatedAtAction(nameof(GetClient), new { id = client.Id }, client);
    }

    [HttpGet("{id}")]
    public ActionResult<Client> GetClient(int id)
    {
        var client = _context.Clients.Find(id);
        if (client == null) return NotFound("Cliente não encontrado.");

        return Ok(client);
    }

    [HttpGet]
    public ActionResult<List<Client>> GetClients()
    {
        return _context.Clients.ToList();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteClient(int id)
    {
        var client = _context.Clients.Find(id);

        if (client == null) return NotFound("Cliente não encontrado");

        _context.Clients.Remove(client);
        _context.SaveChanges();

        return NoContent();
    }

    [HttpPatch("{id}")]
    public ActionResult<Client> UpdateClient(int id, Client updatedClient)
    {
        var client = _context.Clients.Find(id);
        if(client == null) return NotFound("Cliente não encontrado");

        if (updatedClient != null) client.Name = newName;
        if (newPhone != null) client.Phone = newPhone;
        if (newNotes != null) client.Notes = newNotes;

        _context.SaveChanges(); 
        
        return Ok();
    }
}