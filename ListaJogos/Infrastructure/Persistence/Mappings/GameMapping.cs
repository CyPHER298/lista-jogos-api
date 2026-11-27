using ListaJogosDeals.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListaJogosDeals.Infrastructure.Persistence.Mappings;

public class GameMapping : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("GAMES");
        builder.HasKey(g => g.GameId);
        builder.Property(g => g.GameId)
            .HasColumnName("GAME_ID")
            .ValueGeneratedOnAdd();

        builder.Property(g => g.AppId)
            .HasColumnName("APP_ID")
            .IsRequired();
        
        builder.Property(g => g.GameTitle)
            .HasColumnName("GAME_TITLE")
            .IsRequired();

        builder.Property(g => g.Description)
            .HasColumnName("DESCRIPTION");
        
        builder.Property(g => g.GameType)
            .HasColumnName("GAME_TYPE")
            .IsRequired();

        builder.Property(g => g.GameHeaderImg)
            .HasColumnName("GAME_HEADER_IMG");
        
        builder.Property(g => g.Genre)
            .HasColumnName("GENRE")
            .IsRequired();

        builder.Property(g => g.ReleaseDate)
            .HasColumnName("RELEASE_DATE");

        builder.Property(g => g.UpdatedAt)
            .HasColumnName("UPDATED_AT");

    }
}