using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SyncMedAPI.Services.Interfaces;
using System.Security.Claims;

namespace SyncMedAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _service;

    public OrderController(IOrderService service)
    {
        _service = service;
    }

    [Authorize(Roles = "User")]
    [HttpGet]
    public IActionResult GetUserOrders()
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        return Ok(_service.GetOrders(email!));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("all")]
    public IActionResult GetAllOrders()
    {
        return Ok(_service.GetAllOrders());
    }

    [Authorize(Roles = "User")]
    [HttpPost("place")]
    public IActionResult PlaceOrder()
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        var result = _service.PlaceOrder(email!);

        if (!result.Item1)
            return BadRequest(new { status = false, message = result.Item2 });

        return Ok(new { status = true, message = result.Item2 });
    }

    [Authorize(Roles = "User,Admin")]
    [HttpDelete("{orderId}")]
    public IActionResult CancelOrder(int orderId)
    {
        var result = _service.DeleteOrder(orderId);

        if (!result.Item1)
            return BadRequest(new { status = false, message = result.Item2 });

        return Ok(new { status = true, message = result.Item2 });
    }
}

