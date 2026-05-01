using ETicketingSystem.Services.Interfaces;
using ETicketingSystem.Shared.Model.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ETicketingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CheckoutController : ControllerBase
{
    private readonly ICheckoutService _checkoutService;

    public CheckoutController(ICheckoutService checkoutService)
    {
        _checkoutService = checkoutService;
    }

    [HttpPost]
    public async Task<ActionResult<CheckoutResponseDto>> Checkout([FromBody] CheckoutRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _checkoutService.ProcessCheckoutAsync(request, cancellationToken);

        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(result.Response);
    }
}
