using NailSalonManager.Domain.Entities;

namespace NailSalonManager.Application.DTOs;

public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    string? Brand,
    decimal Price,
    int StockQuantity,
    string? ImageUrl,
    Guid CategoryId,
    string CategoryName,
    bool IsActive
);

public record CreateProductDto(
    string Name,
    string Description,
    string? Brand,
    decimal Price,
    int StockQuantity,
    string? ImageUrl,
    Guid CategoryId
);

public record OrderDto(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string CustomerName,
    decimal SubTotal,
    decimal Tax,
    decimal ShippingCost,
    decimal TotalAmount,
    OrderStatus Status,
    DateTime CreatedAt,
    List<OrderItemDto> Items
);

public record OrderItemDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice
);

public record CreateOrderDto(
    Guid CustomerId,
    List<CreateOrderItemDto> Items,
    string? ShippingAddress,
    string? BillingAddress
);

public record CreateOrderItemDto(
    Guid ProductId,
    int Quantity
);
