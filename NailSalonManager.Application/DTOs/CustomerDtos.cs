namespace NailSalonManager.Application.DTOs;

public record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    int LoyaltyPoints,
    DateTime? LastVisit
);

public record CreateCustomerDto(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    DateTime? DateOfBirth
);

public record TechnicianDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string? Specialties,
    bool IsActive
);

public record CreateTechnicianDto(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string? Specialties,
    DateTime HiredDate
);
