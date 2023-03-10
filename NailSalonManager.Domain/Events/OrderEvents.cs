using NailSalonManager.Domain.Entities;

namespace NailSalonManager.Domain.Events;

public class OrderPlacedEvent : DomainEvent
{
    public Guid OrderId { get; }
    public string OrderNumber { get; }
    public Guid CustomerId { get; }
    public decimal TotalAmount { get; }
    public int ItemCount { get; }

    public OrderPlacedEvent(Order order)
    {
        OrderId = order.Id;
        OrderNumber = order.OrderNumber;
        CustomerId = order.CustomerId;
        TotalAmount = order.TotalAmount;
        ItemCount = order.Items.Count;
    }
}

public class CustomerRegisteredEvent : DomainEvent
{
    public Guid CustomerId { get; }
    public string Email { get; }
    public string FullName { get; }

    public CustomerRegisteredEvent(Customer customer)
    {
        CustomerId = customer.Id;
        Email = customer.Email;
        FullName = customer.FullName;
    }
}
