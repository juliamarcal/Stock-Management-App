using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    [HttpPost]
    public IActionResult<Client> PostClient(Client newClient)
    {
        if (newClient == null) {
            return BadRequest("Client data must be provided.");
        }

        return   
    }
}