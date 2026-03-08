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

    // [HttpGet]
    // public ActionResult<Client> GetClients()
    // {
    //     return ;
    // }

    [HttpGet("{id}")]
    public ActionResult<Client> GetClient(string id)
    {

        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null) return NotFound("Produto não encontrado.");

        return Ok(produto);

        return ;
    }
}