using NailSalonManager.Application.DTOs;

namespace NailSalonManager.Application.Interfaces;

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetAllCustomersAsync(CancellationToken cancellationToken = default);
    Task<CustomerDto?> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CustomerDto?> GetCustomerByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto, CancellationToken cancellationToken = default);
    Task UpdateCustomerAsync(Guid id, CreateCustomerDto dto, CancellationToken cancellationToken = default);
    Task AddLoyaltyPointsAsync(Guid customerId, int points, CancellationToken cancellationToken = default);
}

public interface ITechnicianService
{
    Task<IEnumerable<TechnicianDto>> GetAllTechniciansAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TechnicianDto>> GetAvailableTechniciansAsync(DateTime date, CancellationToken cancellationToken = default);
    Task<TechnicianDto?> GetTechnicianByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TechnicianDto> CreateTechnicianAsync(CreateTechnicianDto dto, CancellationToken cancellationToken = default);
    Task UpdateTechnicianAsync(Guid id, CreateTechnicianDto dto, CancellationToken cancellationToken = default);
    Task DeactivateTechnicianAsync(Guid id, CancellationToken cancellationToken = default);
}
