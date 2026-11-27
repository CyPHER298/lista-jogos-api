using ListaJogosDeals.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListaJogosDeals.Infrastructure.Persistence.Mappings;

public class UserWishlistMapping : IEntityTypeConfiguration<UserWishlist>
{
    public void Configure(EntityTypeBuilder<UserWishlist> builder)
    {
        builder.ToTable("USER_WISHLIST");
        
        builder.HasKey(uw => uw.UserWishlistId);
        builder.Property(uw => uw.UserWishlistId)
            .HasColumnName("USER_WHISHLIST_ID")
            .ValueGeneratedOnAdd();

        builder.Property(uw => uw.UserId)
            .HasColumnName("USER_ID")
            .IsRequired();
        
        builder.Property(uw => uw.GameId)
            .HasColumnName("GAME_ID")
            .IsRequired();

        builder.Property(uw => uw.AddedAt)
            .HasColumnName("ADD_AT");
    }
}