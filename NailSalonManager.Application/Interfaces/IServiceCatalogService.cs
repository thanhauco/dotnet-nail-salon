using NailSalonManager.Application.DTOs;

namespace NailSalonManager.Application.Interfaces;

public interface IServiceCatalogService
{
    Task<IEnumerable<ServiceDto>> GetAllServicesAsync(CancellationToken cancellationToken = default);
    Task<ServiceDto?> GetServiceByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ServiceDto> CreateServiceAsync(CreateServiceDto dto, CancellationToken cancellationToken = default);
    Task<ServiceDto> UpdateServiceAsync(Guid id, UpdateServiceDto dto, CancellationToken cancellationToken = default);
    Task DeleteServiceAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ServiceCategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);
}

public interface IAppointmentService
{
    Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync(CancellationToken cancellationToken = default);
    Task<AppointmentDto?> GetAppointmentByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppointmentDto>> GetAppointmentsByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppointmentDto>> GetAppointmentsByTechnicianAsync(Guid technicianId, DateTime date, CancellationToken cancellationToken = default);
    Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto, CancellationToken cancellationToken = default);
    Task<AppointmentDto> UpdateAppointmentStatusAsync(Guid id, UpdateAppointmentStatusDto dto, CancellationToken cancellationToken = default);
    Task CancelAppointmentAsync(Guid id, string? reason, CancellationToken cancellationToken = default);
    Task<bool> IsTimeSlotAvailableAsync(Guid technicianId, DateTime scheduledDateTime, int durationMinutes, CancellationToken cancellationToken = default);
}
