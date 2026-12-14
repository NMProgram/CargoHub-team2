namespace API.Services;

using API.DTOs;

public interface IShipmentService
{
    ICollection<ShipmentResponse> GetAll();
    ShipmentResponse? GetByID(int id);
}
