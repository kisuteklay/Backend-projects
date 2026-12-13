using AddisEats.Api.Models;

namespace AddisEats.Api.Services
{
    public interface IMenuService
    {
        List<MenuItem> GetAll(string? category);
        MenuItem? GetById(int id);
        MenuItem Add(MenuItem item);
    }
}