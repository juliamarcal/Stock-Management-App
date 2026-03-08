[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetUserById(int id)
    {
        
    }
}