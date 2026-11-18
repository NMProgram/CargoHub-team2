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
    public ActionResult<Address[]> GetAddresses()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Address> GetByID(int id)
    {
        Address? address = _service.GetByID(id);
        return address is null ? NotFound() : Ok(address);
    }

    [HttpPost]
    public IActionResult Insert(Address address)
    {
        AddressResponse response = _service.Add(address);
        return CreatedAtAction(nameof(GetByID), response);
    }
}