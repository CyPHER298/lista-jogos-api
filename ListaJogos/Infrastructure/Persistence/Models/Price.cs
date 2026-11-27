using System.ComponentModel.DataAnnotations;

namespace ListaJogosDeals.Infrastructure.Persistence.Models;

public class Price
{
    [Key] public long PriceId { get; set; }
    private Game Game { get; set; }
    [Required] public string GameId { get; set; }
    [Required] public string StoreName { get; set; }
    [Required] public decimal CurrentRetail { get; set; }
    [Required] public decimal CurrentKeyshops { get; set; }
    public decimal HistoricalRetail { get; set; }
    public decimal HistoricalKeyshops { get; set; }
    public int CutPercentage { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
}