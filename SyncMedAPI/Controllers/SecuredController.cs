using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SyncMedAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SecuredController : ControllerBase
{
    [HttpGet("public")]
    [AllowAnonymous]
    public IActionResult Public()
    {
        return Ok("Public Access");
    }

    [HttpGet("user")]
    [Authorize(Roles = "User")]
    public IActionResult GetUserData()
    {
        return Ok("User Access");
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public IActionResult Admin()
    {
        return Ok("Admin Access");
    }

    [HttpGet("both")]
    [Authorize(Roles = "Admin,User")]
    public IActionResult Both()
    {
        return Ok("Both roles access");
    }
}
