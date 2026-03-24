using System.ComponentModel.DataAnnotations;

namespace PhoneStoreApi.DTOs.Order;

public class CheckoutDto
{
    // Thông tin thanh toán giả lập – ví dụ: "MockPayment"
    [Required]
    public string PaymentMethod { get; set; } = "MockPayment";
}
