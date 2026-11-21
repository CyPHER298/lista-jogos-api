using ListaJogosDeals.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListaJogosDeals.Infrastructure.Persistence.Mappings;

public class UserMapping : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("USER");
        
        builder.HasKey(u => u.user_id);
        
        builder.Property(u => u.user_id)
            .HasColumnName("USER_ID")
            .ValueGeneratedOnAdd();
        
        builder.Property(u => u.username)
            .HasColumnName("USERNAME")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.steam_id)
            .HasColumnName("STEAM_ID")
            .IsRequired();

        builder.Property(u => u.avatar_url)
            .HasColumnName("AVATAR_URL");
        
        builder.Property(u => u.profile_url)
            .HasColumnName("PROFILE_URL");
        
        builder.Property(u => u.created_at)
            .HasColumnName("CREATED_AT");
        
        builder.Property(u => u.updated_at)
            .HasColumnName("UPDATED_AT");
    }
    
}