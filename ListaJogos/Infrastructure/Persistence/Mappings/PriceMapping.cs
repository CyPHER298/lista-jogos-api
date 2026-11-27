using ListaJogosDeals.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListaJogosDeals.Infrastructure.Persistence.Mappings;

public class PriceMapping : IEntityTypeConfiguration<Price>
{
    public void Configure(EntityTypeBuilder<Price> builder)
    {
        builder.ToTable("PRICE");
        builder.HasKey(g => g.PriceId);
        builder.Property(g => g.PriceId)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.PriceId)
            .HasColumnName("PRICE_ID")
            .IsRequired();
        
        builder.Property(p => p.GameId)
            .HasColumnName("GAME_ID")
            .IsRequired();
        
        builder.Property(p => p.StoreName)
            .HasColumnName("STORE_NAME")
            .IsRequired();

        builder.Property(p => p.CurrentRetail)
            .HasColumnName("CURRENT_RETAIL");
        
        builder.Property(p => p.CurrentKeyshops)
            .HasColumnName("CURRENT_KEYSHOPS");
        
        builder.Property(p => p.HistoricalRetail)
            .HasColumnName("HISTORICAL_RETAIL");
        
        builder.Property(p => p.HistoricalKeyshops)
            .HasColumnName("HISTORICAL_KEYSHOPS");

        builder.Property(p => p.CutPercentage)
            .HasColumnName("CUT_PERCENTAGE");
        
        builder.Property(p => p.UpdatedAt)
            .HasColumnName("UPDATED_AT");
    }
    
}