using ListaJogosDeals.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListaJogosDeals.Infrastructure.Persistence.Mappings;

public class GameMapping : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("GAMES");
        builder.HasKey(g => g.game_id);
        builder.Property(g => g.game_id)
            .HasColumnName("GAME_ID")
            .ValueGeneratedOnAdd();

        builder.Property(g => g.app_id)
            .HasColumnName("APP_ID")
            .IsRequired();
        
        builder.Property(g => g.game_title)
            .HasColumnName("GAME_TITLE")
            .IsRequired();

        builder.Property(g => g.description)
            .HasColumnName("DESCRIPTION");
        
        builder.Property(g => g.game_type)
            .HasColumnName("GAME_TYPE")
            .IsRequired();

        builder.Property(g => g.game_header_img)
            .HasColumnName("GAME_HEADER_IMG");
        
        builder.Property(g => g.genre)
            .HasColumnName("GENRE")
            .IsRequired();

        builder.Property(g => g.release_date)
            .HasColumnName("RELEASE_DATE");

        builder.Property(g => g.updated_at)
            .HasColumnName("UPDATED_AT");

    }
}