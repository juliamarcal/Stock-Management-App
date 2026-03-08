[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    [HttpPost("{id}")]
    public IActionResult GetUserById(int id)
    {
        
    }
}