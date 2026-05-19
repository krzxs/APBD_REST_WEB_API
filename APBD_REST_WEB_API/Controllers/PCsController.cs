using APBD_REST_WEB_API.DTOs;
using APBD_REST_WEB_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_REST_WEB_API.Controllers;

[ApiController]
[Route("api/pcs")]
[Produces("application/json")]
public class PCsController : ControllerBase
{
    private IPCService _service;

    public PCsController(IPCService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAll();
        return Ok(result);
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetComponentsById([FromRoute] int id)
    {
        var result = await _service.GetWithComponents(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePCRequest request)
    {
        var result = await _service.Create(request);
        return CreatedAtAction(nameof(GetComponentsById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdatePCRequest request)
    {
        var result = await _service.Update(id, request);
        if (!result) return NotFound();
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var result = await _service.Delete(id);
        if (!result) return NotFound();
        return NoContent();
    }
}