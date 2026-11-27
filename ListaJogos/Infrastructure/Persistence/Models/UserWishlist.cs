using System.ComponentModel.DataAnnotations;

namespace ListaJogosDeals.Infrastructure.Persistence.Models;

public class UserWishlist
{
    [Key] public Guid UserWishlistId { get; set; } = Guid.NewGuid();
    private User User { get; set; }
    private List<Game> Games { get; set; }
    [Required] public Guid UserId { get; set; }
    [Required] public List<Guid> GameId { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.MinValue;
}