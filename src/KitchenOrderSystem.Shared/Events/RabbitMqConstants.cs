namespace KitchenOrderSystem.Shared.Events;

public static class RabbitMqConstants
{
    public const string OrderCreatedQueue = "order.created";
    public const string OrderStatusUpdatedQueue = "order.status.updated";
}

public class OrderCreatedEvent
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public int TableNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class OrderStatusUpdatedEvent
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}