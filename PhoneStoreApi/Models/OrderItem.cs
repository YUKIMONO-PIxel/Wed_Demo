using System.ComponentModel.DataAnnotations;

namespace PhoneStoreApi.Models;

public class OrderItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int Quantity { get; set; } = 1;

    // Giá lúc mua (được sao chép từ Product.Price)
    [Range(0, double.MaxValue)]
    public decimal UnitPrice { get; set; }

    // Khóa ngoại tới Order
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    // Khóa ngoại tới Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
}
