namespace PhoneStoreApi.Services;

using PhoneStoreApi.DTOs.Order;
using PhoneStoreApi.Models;

public interface IOrderService
{
    Task<OrderDto> CheckoutAsync(int userId, CheckoutDto checkoutDto);
    Task<List<OrderDto>> GetUserOrdersAsync(int userId);
    Task<List<OrderDto>> GetAllOrdersAsync();   // admin
}
