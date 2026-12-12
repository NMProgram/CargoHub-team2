namespace API.Services;

using API.DTOs;

public interface IClientService
{
    ICollection<ClientResponse> GetAll();
    ClientResponse? GetByID(int id);
}
