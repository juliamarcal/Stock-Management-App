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
    public async public async Task<IActionResult> DeleteClient(int id)
    {
        var client = _context.Clients.Find(id);

        if (!client) return NotFound("Cliente não encontrado");
        
        await _context.Clients.Remove(client);
        _context.Clients.Remove(client);

        await _context.SaveChangesAsync();
    }

    // [HttpPut]
    // public ActionResult<Client> UpdateClient(Client client)
    // {
        
    // }
}