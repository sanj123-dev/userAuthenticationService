using System.ComponentModel.DataAnnotations;

namespace UserAuthenticationDomain.Entities;

public class Session
{
    [Key]
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string DeviceInfo { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}