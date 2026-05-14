using System.ComponentModel.DataAnnotations;

namespace GelebeApi.DTOs;

// ── Auth ──
public record LoginRequestDto(
    [Required] string Username,
    [Required] string Password
);

public record LoginResponseDto(string Token, string RefreshToken, DateTime Expiration);

public record RefreshTokenDto([Required] string RefreshToken);
