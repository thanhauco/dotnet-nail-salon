using Microsoft.AspNetCore.Mvc;
using NailSalonManager.Application.DTOs;
using NailSalonManager.Application.Interfaces;

namespace NailSalonManager.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IServiceCatalogService _serviceCatalogService;
    private readonly ILogger<ServicesController> _logger;

    public ServicesController(
        IServiceCatalogService serviceCatalogService,
        ILogger<ServicesController> logger)
    {
        _serviceCatalogService = serviceCatalogService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceDto>>> GetAll(CancellationToken cancellationToken)
    {
        var services = await _serviceCatalogService.GetAllServicesAsync(cancellationToken);
        return Ok(services);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var service = await _serviceCatalogService.GetServiceByIdAsync(id, cancellationToken);
        if (service == null)
            return NotFound();

        return Ok(service);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceDto>> Create(
        [FromBody] CreateServiceDto dto,
        CancellationToken cancellationToken)
    {
        var service = await _serviceCatalogService.CreateServiceAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = service.Id }, service);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ServiceDto>> Update(
        Guid id,
        [FromBody] UpdateServiceDto dto,
        CancellationToken cancellationToken)
    {
        var service = await _serviceCatalogService.UpdateServiceAsync(id, dto, cancellationToken);
        return Ok(service);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _serviceCatalogService.DeleteServiceAsync(id, cancellationToken);
        return NoContent();
    }
}
