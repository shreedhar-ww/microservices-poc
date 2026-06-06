using Microsoft.AspNetCore.Mvc;

namespace ProductService.Controllers;

/// <summary>
/// A minimal in-memory product catalog. State is per-instance and resets on restart
/// (intentional for the POC — Phase 2 of the roadmap introduces real persistence).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    public record Product(int Id, string Name, decimal Price);

    // Thread-safe seed store shared across requests within this instance.
    private static readonly List<Product> Catalog = new()
    {
        new Product(1, "Mechanical Keyboard", 89.99m),
        new Product(2, "Wireless Mouse", 39.50m),
        new Product(3, "27\" 4K Monitor", 329.00m),
    };
    private static int _nextId = 4;
    private static readonly object Gate = new();

    /// <summary>GET /api/products — list the whole catalog.</summary>
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(Catalog);

    /// <summary>GET /api/products/{id} — fetch a single product.</summary>
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = Catalog.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound(new { message = $"Product {id} not found" }) : Ok(product);
    }

    /// <summary>POST /api/products — add a new product to the catalog.</summary>
    [HttpPost]
    public ActionResult<Product> Create([FromBody] CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Name is required" });

        Product created;
        lock (Gate)
        {
            created = new Product(_nextId++, request.Name, request.Price);
            Catalog.Add(created);
        }
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    public record CreateProductRequest(string Name, decimal Price);
}
