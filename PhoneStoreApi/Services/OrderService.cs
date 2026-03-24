using Microsoft.EntityFrameworkCore;
using PhoneStoreApi.Data;
using PhoneStoreApi.DTOs.Order;
using PhoneStoreApi.Models;

namespace PhoneStoreApi.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    public OrderService(AppDbContext db) => _db = db;

    public async Task<OrderDto> CheckoutAsync(int userId, CheckoutDto checkoutDto)
    {
        // 1. Lấy cart hiện thời
        var cartItems = await _db.CartItems
            .Include(ci => ci.Product)
            .Where(ci => ci.UserId == userId)
            .ToListAsync();

        if (!cartItems.Any())
            throw new InvalidOperationException("Cart is empty.");

        // 2. Tính tổng
        var total = cartItems.Sum(ci => ci.Product.Price * ci.Quantity);

        // 3. Tạo Order
        var order = new Order
        {
            UserId = userId,
            TotalAmount = total,
            Status = "Paid",                    // trong mô phỏng luôn trả về Paid
            CreatedAt = DateTime.UtcNow,
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync(); // để lấy Order.Id

        // 4. Tạo OrderItems
        var orderItems = cartItems.Select(ci => new OrderItem
        {
            OrderId = order.Id,
            ProductId = ci.ProductId,
            UnitPrice = ci.Product.Price,
            Quantity = ci.Quantity
        });

        _db.OrderItems.AddRange(orderItems);

        // 5. Xóa giỏ hàng
        _db.CartItems.RemoveRange(cartItems);

        await _db.SaveChangesAsync();

        // 6. Trả về DTO
        return new OrderDto
        {
            Id = order.Id,
            CreatedAt = order.CreatedAt,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            Items = orderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product?.Name ?? "Unknown",
                UnitPrice = oi.UnitPrice,
                Quantity = oi.Quantity
            }).ToList()
        };
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(int userId)
    {
        var orders = await _db.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var orderDtos = new List<OrderDto>();
        foreach (var o in orders)
        {
            var items = await _db.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == o.Id)
                .ToListAsync();

            orderDtos.Add(new OrderDto
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                Items = items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? "Unknown",
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            });
        }
        return orderDtos;
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _db.Orders
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var result = new List<OrderDto>();
        foreach (var o in orders)
        {
            var items = await _db.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == o.Id)
                .ToListAsync();

            result.Add(new OrderDto
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                Items = items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? "Unknown",
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList()
            });
        }
        return result;
    }
}
