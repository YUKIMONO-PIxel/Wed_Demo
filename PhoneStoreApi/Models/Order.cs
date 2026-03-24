using System.ComponentModel.DataAnnotations;

namespace PhoneStoreApi.Models;

public class Order
{
    [Key]
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Tổng tiền (được tính server side)
    [Range(0, double.MaxValue)]
    public decimal TotalAmount { get; set; }

    // Trạng thái (Pending, Paid, Cancelled,…)
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending";

    // Khóa ngoại tới User
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Danh sách các mặt hàng
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
