using System.Threading;
using System;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    [HttpPost]
    public IActionResult<Client> CreateClient(Client newClient)
    {
        if (newClient == null) {
            return BadRequest("Client data must be provided.");
        }

        ContextCallback.
    }
}