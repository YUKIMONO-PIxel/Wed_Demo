using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStoreApi.Models;

public class CartItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int Quantity { get; set; } = 1;

    // Khóa ngoại tới User
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Khóa ngoại tới Product
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
}
