namespace API.Services;

using API.DTOs;
using API.Factories;
using API.Models;
using API.Repositories;

public class ShipmentService : IShipmentService
{

    private readonly IRepository<Shipment> _repo;
    public ShipmentService(IRepository<Shipment> repo)
    {
        _repo = repo;
    }

    public ICollection<ShipmentResponse> GetAll()
    {
        
        return [.. _repo.FindAll(
            shipment => shipment.Order,
            shipment => shipment.Status,
            shipment => shipment.Method,
            shipment => shipment.PaymentType,
            shipment => shipment.Items
        ).Select(ShipmentFactory.ToResponse)];
    }

    public ShipmentResponse? GetByID(int id)
    {
        Shipment? result = _repo.FindFirst(
            shipment => shipment.ID == id,
            shipment => shipment.Order,
            shipment => shipment.Status,
            shipment => shipment.Method,
            shipment => shipment.PaymentType,
            shipment => shipment.Items
        );
        return result is not null ? ShipmentFactory.ToResponse(result) : null;
    }

}
