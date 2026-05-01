namespace ETicketingSystem.Shared.Model.DTOs;

public class CheckoutResultDto
{
    public bool Success { get; set; }
    public string Error { get; set; } = string.Empty;
    public int StatusCode { get; set; } = 200;
    public CheckoutResponseDto? Response { get; set; }
}
