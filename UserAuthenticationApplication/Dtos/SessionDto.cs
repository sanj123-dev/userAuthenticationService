namespace UserAuthenticationApplication.Dtos;

public class SessionDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string DeviceInfo { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}