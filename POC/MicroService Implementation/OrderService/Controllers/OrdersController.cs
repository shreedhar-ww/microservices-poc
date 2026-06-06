using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers;

/// <summary>
/// A minimal in-memory order book. Each created order is stamped with the server's
/// UTC time so you can see live ordering when calling through the gateway.
/// State is per-instance and resets on restart (POC only).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    public record Order(int Id, int ProductId, int Quantity, DateTime CreatedAtUtc);

    private static readonly List<Order> Orders = new();
    private static int _nextId = 1;
    private static readonly object Gate = new();

    /// <summary>GET /api/orders — list all orders placed so far.</summary>
    [HttpGet]
    public ActionResult<IEnumerable<Order>> GetAll() => Ok(Orders);

    /// <summary>GET /api/orders/{id} — fetch a single order.</summary>
    [HttpGet("{id:int}")]
    public ActionResult<Order> GetById(int id)
    {
        var order = Orders.FirstOrDefault(o => o.Id == id);
        return order is null ? NotFound(new { message = $"Order {id} not found" }) : Ok(order);
    }

    /// <summary>POST /api/orders — place a new order, stamped with the current server time.</summary>
    [HttpPost]
    public ActionResult<Order> Create([FromBody] CreateOrderRequest request)
    {
        if (request.ProductId <= 0)
            return BadRequest(new { message = "ProductId must be a positive integer" });
        if (request.Quantity <= 0)
            return BadRequest(new { message = "Quantity must be at least 1" });

        Order created;
        lock (Gate)
        {
            created = new Order(_nextId++, request.ProductId, request.Quantity, DateTime.UtcNow);
            Orders.Add(created);
        }
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    public record CreateOrderRequest(int ProductId, int Quantity);
}
