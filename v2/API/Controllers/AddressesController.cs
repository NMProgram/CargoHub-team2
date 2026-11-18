using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

using DTOs;
using Models;
using Services;

[ApiController]
[Route("api/[controller]")]
public class AddressesController : ControllerBase
{
    private readonly IAddressService _service;

    public AddressesController(IAddressService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<Address[]>> GetAddresses()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Address>> GetByID(int id)
    {
        Address? address = await _service.GetByID(id);
        return address is null ? NotFound() : Ok(address);
    }

    [HttpPost]
    public async Task<IActionResult> Insert(Address address)
    {
        AddressResponse response = await _service.Add(address);
        return CreatedAtAction(nameof(GetByID), response);
    }
}