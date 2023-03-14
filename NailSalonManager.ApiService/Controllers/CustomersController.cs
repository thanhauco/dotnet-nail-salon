using Microsoft.AspNetCore.Mvc;
using NailSalonManager.Application.DTOs;
using NailSalonManager.Application.Interfaces;

namespace NailSalonManager.ApiService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(
        ICustomerService customerService,
        ILogger<CustomersController> logger)
    {
        _customerService = customerService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll(CancellationToken cancellationToken)
    {
        var customers = await _customerService.GetAllCustomersAsync(cancellationToken);
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var customer = await _customerService.GetCustomerByIdAsync(id, cancellationToken);
        if (customer == null)
            return NotFound();

        return Ok(customer);
    }

    [HttpGet("by-email/{email}")]
    public async Task<ActionResult<CustomerDto>> GetByEmail(string email, CancellationToken cancellationToken)
    {
        var customer = await _customerService.GetCustomerByEmailAsync(email, cancellationToken);
        if (customer == null)
            return NotFound();

        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(
        [FromBody] CreateCustomerDto dto,
        CancellationToken cancellationToken)
    {
        var customer = await _customerService.CreateCustomerAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] CreateCustomerDto dto,
        CancellationToken cancellationToken)
    {
        await _customerService.UpdateCustomerAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id}/loyalty-points")]
    public async Task<IActionResult> AddLoyaltyPoints(
        Guid id,
        [FromBody] int points,
        CancellationToken cancellationToken)
    {
        await _customerService.AddLoyaltyPointsAsync(id, points, cancellationToken);
        return NoContent();
    }
}
