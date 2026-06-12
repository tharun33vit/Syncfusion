using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SyncMedAPI.Models;
using SyncMedAPI.Services.Interfaces;

namespace SyncMedAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _service;

    public UserController(IUserService service)
    {
        _service = service;
    }

    [HttpPost("signup")]
    [AllowAnonymous]
    public IActionResult SignUp(SignupUserDetails user)
    {
        var result = _service.SignUp(user);

        if (!result.Item1)
            return BadRequest(new { status = false, message = result.Item2 });

        return Ok(new { status = true, message = result.Item2 });
    }

    [Authorize]
    [HttpPost("recharge")]
    public IActionResult Recharge(decimal amount)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var result = _service.Recharge(userId, amount);

        if (!result.Item1)
            return BadRequest(new { status = false, message = result.Item2 });

        return Ok(new { status = true, message = result.Item2 });
    }
}