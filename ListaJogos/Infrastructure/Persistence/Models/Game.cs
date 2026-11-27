using System.ComponentModel.DataAnnotations;

namespace ListaJogosDeals.Infrastructure.Persistence.Models;

public class Game
{
    [Key] public Guid GameId { get; set; } = Guid.NewGuid();
    [Required] public long AppId { get; set; }
    [Required] public string GameTitle { get; set; }
    public string Description { get; set; }
    [Required] public string GameType { get; set; }
    public string GameHeaderImg { get; set; }
    [Required] public string Genre { get; set; }
    public string ReleaseDate { get; set; }
    public DateTime UpdatedAt { get; set; }
}