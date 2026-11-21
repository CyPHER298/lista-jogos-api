using ListaJogosDeals.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListaJogosDeals.Infrastructure.Persistence.Mappings;

public class PriceMapping : IEntityTypeConfiguration<Price>
{
    public void Configure(EntityTypeBuilder<Price> builder)
    {
        builder.ToTable("PRICE");
        builder.HasKey(g => g.price_id);
        builder.Property(g => g.price_id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.price_id)
            .HasColumnName("PRICE_ID")
            .IsRequired();
        
        builder.Property(p => p.game_id)
            .HasColumnName("GAME_ID")
            .IsRequired();
        
        builder.Property(p => p.store_name)
            .HasColumnName("STORE_NAME")
            .IsRequired();

        builder.Property(p => p.current_retail)
            .HasColumnName("CURRENT_RETAIL");
        
        builder.Property(p => p.current_keyshops)
            .HasColumnName("CURRENT_KEYSHOPS");
        
        builder.Property(p => p.historical_retail)
            .HasColumnName("HISTORICAL_RETAIL");
        
        builder.Property(p => p.historical_keyshops)
            .HasColumnName("HISTORICAL_KEYSHOPS");

        builder.Property(p => p.cut_percentage)
            .HasColumnName("CUT_PERCENTAGE");
        
        builder.Property(p => p.updated_at)
            .HasColumnName("UPDATED_AT");
    }
    
}