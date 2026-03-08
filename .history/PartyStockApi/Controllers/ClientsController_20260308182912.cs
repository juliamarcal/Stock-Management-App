using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    [HttpPost]
    public IActionResult PostClient(Client client)
    {
              if (newProduct == null)
        {
            return BadRequest("Product data must be provided.");
        }

        // In a real application, you would save the product to a database
        newProduct.Id = _products.Count + 1; // Assign a simple ID
        _products.Add(newProduct);

        // Return a 201 Created status code and a Location header
        return CreatedAtAction(nameof(GetProductById), new { id = newProduct.Id }, newProduct);  
    }
}