using Microsoft.EntityFrameworkCore;
using NailSalonManager.Application.DTOs;
using NailSalonManager.Application.Exceptions;
using NailSalonManager.Application.Interfaces;
using NailSalonManager.Domain.Entities;
using NailSalonManager.Domain.Interfaces;
using NailSalonManager.Infrastructure.Data;

namespace NailSalonManager.Application.Services;

public class OrderService : IOrderService
{
    private readonly NailSalonDbContext _context;
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Customer> _customerRepository;

    public OrderService(
        NailSalonDbContext context,
        IRepository<Order> orderRepository,
        IRepository<Product> productRepository,
        IRepository<Customer> customerRepository)
    {
        _context = context;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _customerRepository = customerRepository;
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync(CancellationToken cancellationToken = default)
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

        return orders.Select(MapToDto);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        return order == null ? null : MapToDto(order);
    }

    public async Task<IEnumerable<OrderDto>> GetOrdersByCustomerAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var orders = await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

        return orders.Select(MapToDto);
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(dto.CustomerId, cancellationToken);
        if (customer == null)
            throw new NotFoundException(nameof(Customer), dto.CustomerId);

        if (dto.Items == null || !dto.Items.Any())
            throw new BusinessRuleException("Order must contain at least one item");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = GenerateOrderNumber(),
            CustomerId = dto.CustomerId,
            ShippingAddress = dto.ShippingAddress,
            BillingAddress = dto.BillingAddress,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        decimal subTotal = 0;
        foreach (var itemDto in dto.Items)
        {
            var product = await _productRepository.GetByIdAsync(itemDto.ProductId, cancellationToken);
            if (product == null)
                throw new NotFoundException(nameof(Product), itemDto.ProductId);

            if (product.StockQuantity < itemDto.Quantity)
                throw new BusinessRuleException($"Insufficient stock for product {product.Name}");

            var orderItem = new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = itemDto.ProductId,
                Quantity = itemDto.Quantity,
                UnitPrice = product.Price,
                TotalPrice = product.Price * itemDto.Quantity
            };

            order.Items.Add(orderItem);
            subTotal += orderItem.TotalPrice;

            // Update stock
            product.StockQuantity -= itemDto.Quantity;
            await _productRepository.UpdateAsync(product, cancellationToken);
        }

        order.SubTotal = subTotal;
        order.Tax = subTotal * 0.08m; // 8% tax
        order.ShippingCost = subTotal > 50 ? 0 : 5.99m; // Free shipping over $50
        order.TotalAmount = order.SubTotal + order.Tax + order.ShippingCost;

        await _orderRepository.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // Award loyalty points (1 point per dollar)
        customer.LoyaltyPoints += (int)order.TotalAmount;
        await _customerRepository.UpdateAsync(customer, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetOrderByIdAsync(order.Id, cancellationToken)
            ?? throw new Exception("Failed to retrieve created order");
    }

    public async Task UpdateOrderStatusAsync(Guid id, OrderStatus status, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(id, cancellationToken);
        if (order == null)
            throw new NotFoundException(nameof(Order), id);

        order.Status = status;
        await _orderRepository.UpdateAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }

    private static OrderDto MapToDto(Order order)
    {
        var items = order.Items.Select(i => new OrderItemDto(
            i.ProductId,
            i.Product?.Name ?? string.Empty,
            i.Quantity,
            i.UnitPrice,
            i.TotalPrice
        )).ToList();

        return new OrderDto(
            order.Id,
            order.OrderNumber,
            order.CustomerId,
            order.Customer?.FullName ?? string.Empty,
            order.SubTotal,
            order.Tax,
            order.ShippingCost,
            order.TotalAmount,
            order.Status,
            order.CreatedAt,
            items
        );
    }
}
