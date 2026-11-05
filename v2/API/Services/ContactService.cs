using API.Models;
using API.Repositories;

namespace API.Services;

public class ContactService(IRepository<Contact> repo)
{
    public ICollection<Contact> GetAddresses() => repo.GetAll();
}