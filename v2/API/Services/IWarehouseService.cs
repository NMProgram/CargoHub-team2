namespace API.Services;

using API.DTOs;

public interface IWarehouseService
{
    ICollection<WarehouseResponse> GetAll();
    WarehouseResponse? GetByID(int id);
}
