using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SyncMedAPI.Services.Interfaces;

namespace SyncMedAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "User,Admin")]
public class OrderItemController : ControllerBase
{
    private readonly IOrderItemService _service;

    public OrderItemController(IOrderItemService service)
    {
        _service = service;
    }

    [HttpGet("{orderId}")]
    public IActionResult GetItems(int orderId)
    {
        return Ok(_service.GetOrderItems(orderId));
    }
}