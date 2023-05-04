using Microsoft.EntityFrameworkCore;
using NailSalonManager.Domain.Entities;
using NailSalonManager.Infrastructure.Data;

namespace NailSalonManager.Application.Services;

public interface IInventoryService
{
    Task<List<ProductAlertDto>> GetLowStockAlertsAsync(CancellationToken cancellationToken = default);
    Task<List<ProductAlertDto>> GetOutOfStockProductsAsync(CancellationToken cancellationToken = default);
    Task CheckAndNotifyLowStockAsync(CancellationToken cancellationToken = default);
}

public class ProductAlertDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public string AlertLevel { get; set; } = string.Empty; // "Low", "Critical", "Out"
}

public class InventoryService : IInventoryService
{
    private readonly NailSalonDbContext _context;
    private readonly ILogger<InventoryService> _logger;
    private readonly INotificationService _notificationService;
    private const int LOW_STOCK_THRESHOLD = 10;
    private const int CRITICAL_STOCK_THRESHOLD = 5;

    public InventoryService(
        NailSalonDbContext context,
        ILogger<InventoryService> logger,
        INotificationService notificationService)
    {
        _context = context;
        _logger = logger;
        _notificationService = notificationService;
    }

    public async Task<List<ProductAlertDto>> GetLowStockAlertsAsync(CancellationToken cancellationToken = default)
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.StockQuantity <= LOW_STOCK_THRESHOLD && p.StockQuantity > 0)
            .Select(p => new ProductAlertDto
            {
                ProductId = p.Id,
                ProductName = p.Name,
                Category = p.Category != null ? p.Category.Name : "Uncategorized",
                CurrentStock = p.StockQuantity,
                MinimumStock = LOW_STOCK_THRESHOLD,
                AlertLevel = p.StockQuantity <= CRITICAL_STOCK_THRESHOLD ? "Critical" : "Low"
            })
            .ToListAsync(cancellationToken);

        return products;
    }

    public async Task<List<ProductAlertDto>> GetOutOfStockProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.StockQuantity == 0)
            .Select(p => new ProductAlertDto
            {
                ProductId = p.Id,
                ProductName = p.Name,
                Category = p.Category != null ? p.Category.Name : "Uncategorized",
                CurrentStock = 0,
                MinimumStock = LOW_STOCK_THRESHOLD,
                AlertLevel = "Out"
            })
            .ToListAsync(cancellationToken);

        return products;
    }

    public async Task CheckAndNotifyLowStockAsync(CancellationToken cancellationToken = default)
    {
        var lowStockProducts = await GetLowStockAlertsAsync(cancellationToken);
        var outOfStockProducts = await GetOutOfStockProductsAsync(cancellationToken);

        if (lowStockProducts.Any())
        {
            var criticalCount = lowStockProducts.Count(p => p.AlertLevel == "Critical");
            var lowCount = lowStockProducts.Count(p => p.AlertLevel == "Low");

            var message = $"Inventory Alert: {criticalCount} critical, {lowCount} low stock items";
            await _notificationService.SendDashboardUpdateAsync(new
            {
                type = "inventory_alert",
                message,
                criticalCount,
                lowCount,
                products = lowStockProducts.Take(5)
            });

            _logger.LogWarning("Low stock alert: {CriticalCount} critical, {LowCount} low", criticalCount, lowCount);
        }

        if (outOfStockProducts.Any())
        {
            var message = $"Out of Stock Alert: {outOfStockProducts.Count} products unavailable";
            await _notificationService.SendDashboardUpdateAsync(new
            {
                type = "out_of_stock_alert",
                message,
                count = outOfStockProducts.Count,
                products = outOfStockProducts.Take(5)
            });

            _logger.LogError("Out of stock alert: {Count} products", outOfStockProducts.Count);
        }
    }
}
