using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SyncMedAPI.Services.Interfaces;

 
namespace SyncMedAPI.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
   
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _service;
 
        public AdminController(IAdminService service)
        {
            _service = service;
        }
       
        [Authorize(Roles = "Admin")]
        [HttpPost("create")]
        public IActionResult CreateAdmin(SignupUserDetails request)
        {
            var result = _service.CreateAdmin(request);
 
            if (!result.Item1)
                return BadRequest(new { success = false, message = result.Item2 });
 
            return Ok(new { success = true, message = result.Item2 });
        }
    }
}