namespace API.Services;

using API.DTOs;

public interface ILocationService
{
    ICollection<LocationResponse> GetAll();
    LocationResponse? GetByID(int id);
}
