using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestAppProject.Models;
using TestAppProject.Repositories;

namespace TestAppProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repo;

    public ProductsController(IProductRepository repo)
    {
        _repo = repo;
    }

    // anonymous health check 
    [HttpGet("health" )]
    [AllowAnonymous]
    public IActionResult Health() => Ok(new { status = "OK" });

    // create product - secured
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
    {
        if (dto is null) return BadRequest();
        var p = new Product(Guid.NewGuid(), dto.Name, dto.Colour, dto.Price);
        await _repo.AddAsync(p);
        return CreatedAtAction(nameof(GetAll), new { id = p.Id }, p);
    }

    // get all or by colour - secured
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll([FromQuery] string? colour)
    {
        IEnumerable<Product> items = string.IsNullOrEmpty(colour)
            ? await _repo.GetAllAsync()
            : await _repo.GetByColourAsync(colour);
        return Ok(items);
    }
}

public record ProductCreateDto(string Name, string Colour, decimal Price);
