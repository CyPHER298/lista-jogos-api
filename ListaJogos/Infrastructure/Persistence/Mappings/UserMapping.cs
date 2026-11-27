using ListaJogosDeals.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListaJogosDeals.Infrastructure.Persistence.Mappings;

public class UserMapping : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("USER");
        
        builder.HasKey(u => u.UserId);
        
        builder.Property(u => u.UserId)
            .HasColumnName("USER_ID")
            .ValueGeneratedOnAdd();
        
        builder.Property(u => u.Username)
            .HasColumnName("USERNAME")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.SteamId)
            .HasColumnName("STEAM_ID")
            .IsRequired();

        builder.Property(u => u.AvatarUrl)
            .HasColumnName("AVATAR_URL");
        
        builder.Property(u => u.ProfileUrl)
            .HasColumnName("PROFILE_URL");
        
        builder.Property(u => u.CreatedAt)
            .HasColumnName("CREATED_AT");
        
        builder.Property(u => u.UpdatedAt)
            .HasColumnName("UPDATED_AT");
    }
    
}