using Microsoft.EntityFrameworkCore;
using NailSalonManager.Application.DTOs;
using NailSalonManager.Application.Exceptions;
using NailSalonManager.Application.Interfaces;
using NailSalonManager.Domain.Entities;
using NailSalonManager.Domain.Interfaces;
using NailSalonManager.Infrastructure.Data;

namespace NailSalonManager.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly NailSalonDbContext _context;
    private readonly IRepository<Customer> _customerRepository;

    public CustomerService(
        NailSalonDbContext context,
        IRepository<Customer> customerRepository)
    {
        _context = context;
        _customerRepository = customerRepository;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllCustomersAsync(CancellationToken cancellationToken = default)
    {
        var customers = await _customerRepository.GetAllAsync(cancellationToken);
        return customers.Select(MapToDto);
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(id, cancellationToken);
        return customer == null ? null : MapToDto(customer);
    }

    public async Task<CustomerDto?> GetCustomerByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var customers = await _customerRepository.FindAsync(c => c.Email == email, cancellationToken);
        var customer = customers.FirstOrDefault();
        return customer == null ? null : MapToDto(customer);
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerDto dto, CancellationToken cancellationToken = default)
    {
        // Check if email already exists
        var existing = await GetCustomerByEmailAsync(dto.Email, cancellationToken);
        if (existing != null)
            throw new ConflictException($"Customer with email {dto.Email} already exists");

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            DateOfBirth = dto.DateOfBirth,
            LoyaltyPoints = 0,
            CreatedAt = DateTime.UtcNow
        };

        await _customerRepository.AddAsync(customer, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(customer);
    }

    public async Task UpdateCustomerAsync(Guid id, CreateCustomerDto dto, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(id, cancellationToken);
        if (customer == null)
            throw new NotFoundException(nameof(Customer), id);

        customer.FirstName = dto.FirstName;
        customer.LastName = dto.LastName;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.DateOfBirth = dto.DateOfBirth;

        await _customerRepository.UpdateAsync(customer, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddLoyaltyPointsAsync(Guid customerId, int points, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken);
        if (customer == null)
            throw new NotFoundException(nameof(Customer), customerId);

        customer.LoyaltyPoints += points;
        await _customerRepository.UpdateAsync(customer, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static CustomerDto MapToDto(Customer customer)
    {
        return new CustomerDto(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Email,
            customer.Phone,
            customer.LoyaltyPoints,
            customer.LastVisit
        );
    }
}
