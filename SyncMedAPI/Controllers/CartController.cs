using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SyncMedAPI.Services.Interfaces;
using System.Security.Claims;

namespace SyncMedAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _service;

    public CartController(ICartService service)
    {
        _service = service;
    }
    [Authorize(Roles = "User,Admin")]
    [HttpPost("add")]
    public IActionResult Add(int medicineId, int quantity)
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        var result = _service.AddToCart(email!, medicineId, quantity);

        if (!result.Item1)
            return BadRequest(new { status = false, message = result.Item2 });

        return Ok(new { status = true, message = result.Item2 });
    }
    [Authorize(Roles = "User,Admin")]
    [HttpGet]
    public IActionResult GetCart()
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        var data = _service.GetCart(email!);

        return Ok(data);
    }
    [Authorize(Roles = "User,Admin")]
    [HttpPut]
    public IActionResult Update(int cartId, int quantity)
    {
       var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
 
        var result = _service.UpdateCart(email!,cartId, quantity);

        if (!result.Item1)
            return BadRequest(new { status = false, message = result.Item2 });

        return Ok(new { status = true, message = result.Item2 });
    }
    [Authorize(Roles = "User,Admin")]
    [HttpDelete("{cartId}")]
    public IActionResult Remove(int cartId)
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
 
        var result = _service.RemoveFromCart(email!,cartId);

        if (!result.Item1)
            return NotFound(new { status = false, message = result.Item2 });

        return Ok(new { status = true, message = result.Item2 });
    }
    [Authorize(Roles = "User,Admin")]
    [HttpDelete("clear")]
    public IActionResult ClearCart()
    {
        var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        var result = _service.ClearCart(email!);

        if (!result.Item1)
            return BadRequest(new { status = false, message = result.Item2 });

        return Ok(new { status = true, message = result.Item2 });
    }
}
