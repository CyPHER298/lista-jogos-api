using System.ComponentModel.DataAnnotations;

namespace ListaJogosDeals.Infrastructure.Persistence.Models;

public class User
{
    [Key] public Guid UserId { get; set; } = Guid.NewGuid();
    [Required] public long SteamId { get; set; }
    [Required] public string Username { get; set; }
    public string AvatarUrl { get; set; }
    public string ProfileUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}