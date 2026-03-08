using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    [HttpPost()]
    public IActionResult GetUserById(int id)
    {
        
    }
}