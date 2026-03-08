using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    [HttpPost]
    public IActionResult PostClient(Client newClient)
    {
        if (newClient == null) {
            return BadRequest("Client data must be provided.");
        }

        newProduct.Id = _products.Count + 1;
        _products.Add(newProduct);

        return CreatedAtAction(nameof(GetProductById), new { id = newProduct.Id }, newProduct);  
    }
}