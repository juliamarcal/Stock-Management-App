using System.Threading;
using System;
using Microsoft.AspNetCore.Mvc;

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
}