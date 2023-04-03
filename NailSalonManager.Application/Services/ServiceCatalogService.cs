using Microsoft.EntityFrameworkCore;
using NailSalonManager.Application.DTOs;
using NailSalonManager.Application.Exceptions;
using NailSalonManager.Application.Interfaces;
using NailSalonManager.Domain.Entities;
using NailSalonManager.Domain.Interfaces;
using NailSalonManager.Infrastructure.Data;

namespace NailSalonManager.Application.Services;

public class ServiceCatalogService : IServiceCatalogService
{
    private readonly NailSalonDbContext _context;
    private readonly IRepository<Service> _serviceRepository;
    private readonly IRepository<ServiceCategory> _categoryRepository;

    public ServiceCatalogService(
        NailSalonDbContext context,
        IRepository<Service> serviceRepository,
        IRepository<ServiceCategory> categoryRepository)
    {
        _context = context;
        _serviceRepository = serviceRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<ServiceDto>> GetAllServicesAsync(CancellationToken cancellationToken = default)
    {
        var services = await _context.Services
            .Include(s => s.Category)
            .Where(s => s.IsActive)
            .ToListAsync(cancellationToken);

        return services.Select(s => MapToDto(s));
    }

    public async Task<ServiceDto?> GetServiceByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var service = await _context.Services
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

        return service == null ? null : MapToDto(service);
    }

    public async Task<ServiceDto> CreateServiceAsync(CreateServiceDto dto, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId, cancellationToken);
        if (category == null)
            throw new NotFoundException(nameof(ServiceCategory), dto.CategoryId);

        var service = new Service
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            DurationMinutes = dto.DurationMinutes,
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _serviceRepository.AddAsync(service, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetServiceByIdAsync(service.Id, cancellationToken) 
            ?? throw new Exception("Failed to retrieve created service");
    }

    public async Task<ServiceDto> UpdateServiceAsync(Guid id, UpdateServiceDto dto, CancellationToken cancellationToken = default)
    {
        var service = await _serviceRepository.GetByIdAsync(id, cancellationToken);
        if (service == null)
            throw new NotFoundException(nameof(Service), id);

        service.Name = dto.Name;
        service.Description = dto.Description;
        service.DurationMinutes = dto.DurationMinutes;
        service.Price = dto.Price;
        service.CategoryId = dto.CategoryId;
        service.IsActive = dto.IsActive;
        service.UpdatedAt = DateTime.UtcNow;

        await _serviceRepository.UpdateAsync(service, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetServiceByIdAsync(id, cancellationToken)
            ?? throw new Exception("Failed to retrieve updated service");
    }

    public async Task DeleteServiceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var service = await _serviceRepository.GetByIdAsync(id, cancellationToken);
        if (service == null)
            throw new NotFoundException(nameof(Service), id);

        service.IsActive = false;
        service.UpdatedAt = DateTime.UtcNow;

        await _serviceRepository.UpdateAsync(service, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<ServiceCategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        return categories.Select(c => new ServiceCategoryDto(c.Id, c.Name, c.Description));
    }

    private static ServiceDto MapToDto(Service service)
    {
        return new ServiceDto(
            service.Id,
            service.Name,
            service.Description,
            service.DurationMinutes,
            service.Price,
            service.CategoryId,
            service.Category?.Name ?? string.Empty,
            service.IsActive
        );
    }
}
