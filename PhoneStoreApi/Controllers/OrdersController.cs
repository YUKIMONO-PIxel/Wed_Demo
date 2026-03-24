using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStoreApi.DTOs.Order;
using PhoneStoreApi.Services;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
namespace PhoneStoreApi.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    public OrdersController(IOrderService service) => _service = service;

    private int GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ??
                    User.FindFirst(JwtRegisteredClaimNames.Sub);
        return int.Parse(claim!.Value);
    }

    // USER: xem lịch sử cá nhân
    [HttpGet("my")]
    public async Task<IActionResult> MyOrders()
    {
        var orders = await _service.GetUserOrdersAsync(GetUserId());
        return Ok(orders);
    }

    // ADMIN: xem tất cả
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AllOrders()
    {
        var orders = await _service.GetAllOrdersAsync();
        return Ok(orders);
    }

    // USER: thanh toán (checkout)
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutDto dto)
    {
        try
        {
            var order = await _service.CheckoutAsync(GetUserId(), dto);
            return Ok(order);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
