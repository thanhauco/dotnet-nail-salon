namespace NailSalonManager.Application.DTOs;

public record ServiceDto(
    Guid Id,
    string Name,
    string Description,
    int DurationMinutes,
    decimal Price,
    Guid CategoryId,
    string CategoryName,
    bool IsActive
);

public record CreateServiceDto(
    string Name,
    string Description,
    int DurationMinutes,
    decimal Price,
    Guid CategoryId
);

public record UpdateServiceDto(
    string Name,
    string Description,
    int DurationMinutes,
    decimal Price,
    Guid CategoryId,
    bool IsActive
);

public record ServiceCategoryDto(
    Guid Id,
    string Name,
    string Description
);
