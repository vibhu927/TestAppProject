using TestAppProject.Models;

namespace TestAppProject.Repositories;

public interface IProductRepository
{
    Task AddAsync(Product p);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<IEnumerable<Product>> GetByColourAsync(string colour);
}
