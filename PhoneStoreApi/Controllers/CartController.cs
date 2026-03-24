using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PhoneStoreApi.DTOs.Cart;
using PhoneStoreApi.Services;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
namespace PhoneStoreApi.Controllers;


[ApiController]
[Route("api/cart")]
[Authorize]   // phải đăng nhập
public class CartController : ControllerBase
{
    private readonly ICartService _service;
    public CartController(ICartService service) => _service = service;

    // Lấy userId từ JWT
    private int GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier) ??
                    User.FindFirst(JwtRegisteredClaimNames.Sub);
        return int.Parse(claim!.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var cart = await _service.GetCartAsync(GetUserId());
        return Ok(cart);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
    {
        await _service.AddToCartAsync(GetUserId(), dto);
        return Ok(new { message = "Added to cart." });
    }

    [HttpDelete("{cartItemId:int}")]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var ok = await _service.RemoveFromCartAsync(GetUserId(), cartItemId);
        return ok ? Ok(new { message = "Removed." }) : NotFound();
    }

    [HttpPost("clear")]
    public async Task<IActionResult> Clear()
    {
        await _service.ClearCartAsync(GetUserId());
        return Ok(new { message = "Cart cleared." });
    }
}
