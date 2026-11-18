namespace API.Controllers;

using DTOs;
using Models;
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
    public IActionResult Insert(Address address)
    {
        AddressResponse response = _service.Add(address);
        return CreatedAtAction(nameof(GetByID), response);
    }
}