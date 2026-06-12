using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SyncMedAPI.Models;
using SyncMedAPI.Services.Interfaces;

namespace SyncMedAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicineController : ControllerBase
{
    private readonly IMedicineService _service;

    public MedicineController(IMedicineService service)
    {
        _service = service;
    }

    [Authorize(Roles = "User,Admin")]
    [HttpGet]
    public IActionResult GetAll()
    {
        var result = _service.GetAllMedicines();

        if (!result.Item1)
            return NotFound(new
            {
                status = false,
                message = result.Item2
            });

        return Ok(new
        {
            status = true,
            message = result.Item2,
            data = result.Item3
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var result = _service.GetMedicineById(id);

        if (!result.Item1)
            return NotFound(new
            {
                status = false,
                message = result.Item2
            });

        return Ok(new
        {
            status = true,
            message = result.Item2,
            data = result.Item3
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Add([FromBody] MedicineDetails medicine)
    {
        var result = _service.AddMedicine(medicine);

        if (!result.Item1)
            return BadRequest(new
            {
                status = false,
                message = result.Item2
            });

        return Ok(new
        {
            status = true,
            message = result.Item2
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] MedicineDetails medicine)
    {
        var result = _service.UpdateMedicine(id, medicine);

        if (!result.Item1)
            return BadRequest(new
            {
                status = false,
                message = result.Item2
            });

        return Ok(new
        {
            status = true,
            message = result.Item2
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var result = _service.DeleteMedicine(id);

        if (!result.Item1)
            return NotFound(new
            {
                status = false,
                message = result.Item2
            });

        return Ok(new
        {
            status = true,
            message = result.Item2
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("expired")]
    public IActionResult GetExpired()
    {
        var result = _service.GetExpiry();

        if (!result.Item1)
            return NotFound(new
            {
                status = false,
                message = result.Item2
            });

        return Ok(new
        {
            status = true,
            message = result.Item2,
            data = result.Item3
        });
    }
}