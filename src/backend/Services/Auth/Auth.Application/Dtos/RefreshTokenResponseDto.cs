namespace Auth.Application.Dtos;

public sealed class RefreshTokenResponseDto {
    public string   AccessToken  { get; set; } = default!;
    public string   RefreshToken { get; set; } = default!;
    public DateTime ExpiresAt    { get; set; }
}