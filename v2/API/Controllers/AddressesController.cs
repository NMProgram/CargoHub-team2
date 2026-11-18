namespace API.Controllers;

using DTOs;
using Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AddressesController : ControllerBase
{
    private readonly IAddressService _service;

    public AddressesController(IAddressService service) => _service = service;

    [HttpGet]
    public ActionResult<AddressResponse[]> GetAddresses()
    {
        ICollection<AddressResponse> results = _service.GetAll();
        return results.Count == 0 ? NotFound(results) : Ok(results);
    }

    [HttpGet("{id}")]
    public ActionResult<AddressResponse> GetByID(int id)
    {
        AddressResponse? response = _service.GetByID(id);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpPost]
    public IActionResult Insert(CreateAddressRequest address)
    {
        AddressResponse response = _service.Add(address);
        return CreatedAtAction(nameof(GetByID), new { id = response.ID }, response);
    }

    [HttpPut("{id}")]
    public ActionResult<AddressResponse> Update(int id, UpdateAddressRequest address)
    {
        AddressResponse? response = _service.Update(id, address);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpDelete("{id}")]
    public ActionResult<AddressResponse> Remove(int id)
    {
        bool deleted = _service.Delete(id);
        return deleted ? NoContent() : NotFound();
    }
}