using Microsoft.EntityFrameworkCore;
using NailSalonManager.Application.DTOs;
using NailSalonManager.Application.Exceptions;
using NailSalonManager.Application.Interfaces;
using NailSalonManager.Domain.Entities;
using NailSalonManager.Domain.Interfaces;
using NailSalonManager.Infrastructure.Data;

namespace NailSalonManager.Application.Services;

public class TechnicianService : ITechnicianService
{
    private readonly NailSalonDbContext _context;
    private readonly IRepository<Technician> _technicianRepository;

    public TechnicianService(
        NailSalonDbContext context,
        IRepository<Technician> technicianRepository)
    {
        _context = context;
        _technicianRepository = technicianRepository;
    }

    public async Task<IEnumerable<TechnicianDto>> GetAllTechniciansAsync(CancellationToken cancellationToken = default)
    {
        var technicians = await _technicianRepository.GetAllAsync(cancellationToken);
        return technicians.Select(MapToDto);
    }

    public async Task<IEnumerable<TechnicianDto>> GetAvailableTechniciansAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        var technicians = await _context.Technicians
            .Include(t => t.Shifts)
            .Where(t => t.IsActive && t.Shifts.Any(s => s.Date.Date == date.Date))
            .ToListAsync(cancellationToken);

        return technicians.Select(MapToDto);
    }

    public async Task<TechnicianDto?> GetTechnicianByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var technician = await _technicianRepository.GetByIdAsync(id, cancellationToken);
        return technician == null ? null : MapToDto(technician);
    }

    public async Task<TechnicianDto> CreateTechnicianAsync(CreateTechnicianDto dto, CancellationToken cancellationToken = default)
    {
        var technician = new Technician
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            Specialties = dto.Specialties,
            HiredDate = dto.HiredDate,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _technicianRepository.AddAsync(technician, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(technician);
    }

    public async Task UpdateTechnicianAsync(Guid id, CreateTechnicianDto dto, CancellationToken cancellationToken = default)
    {
        var technician = await _technicianRepository.GetByIdAsync(id, cancellationToken);
        if (technician == null)
            throw new NotFoundException(nameof(Technician), id);

        technician.FirstName = dto.FirstName;
        technician.LastName = dto.LastName;
        technician.Email = dto.Email;
        technician.Phone = dto.Phone;
        technician.Specialties = dto.Specialties;
        technician.HiredDate = dto.HiredDate;

        await _technicianRepository.UpdateAsync(technician, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateTechnicianAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var technician = await _technicianRepository.GetByIdAsync(id, cancellationToken);
        if (technician == null)
            throw new NotFoundException(nameof(Technician), id);

        technician.IsActive = false;
        await _technicianRepository.UpdateAsync(technician, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static TechnicianDto MapToDto(Technician technician)
    {
        return new TechnicianDto(
            technician.Id,
            technician.FirstName,
            technician.LastName,
            technician.Email,
            technician.Phone,
            technician.Specialties,
            technician.IsActive
        );
    }
}
