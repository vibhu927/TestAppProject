using TestAppProject.Models;

namespace TestAppProject.Repositories;

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _items = new();

    public Task AddAsync(Product p)
    {
        _items.Add(p);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Product>> GetAllAsync() => Task.FromResult<IEnumerable<Product>>(_items);

    public Task<IEnumerable<Product>> GetByColourAsync(string colour)
    {
        var items = _items.Where(p => string.Equals(p.Colour, colour, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(items);
    }
}
