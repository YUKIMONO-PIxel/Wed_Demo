namespace PhoneStoreApi.DTOs.Order;

public class OrderDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public List<OrderItemDto> Items { get; set; } = new();
}
