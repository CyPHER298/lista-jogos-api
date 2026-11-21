using ListaJogosDeals.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ListaJogosDeals.Infrastructure.Persistence.Mappings;

public class UserWishlistMapping : IEntityTypeConfiguration<UserWishlist>
{
    public void Configure(EntityTypeBuilder<UserWishlist> builder)
    {
        builder.ToTable("USER_WISHLIST");
        
        builder.HasKey(uw => uw.user_wishlist_id);
        builder.Property(uw => uw.user_wishlist_id)
            .HasColumnName("USER_WHISHLIST_ID")
            .ValueGeneratedOnAdd();

        builder.Property(uw => uw.user_id)
            .HasColumnName("USER_ID")
            .IsRequired();
        
        builder.Property(uw => uw.game_id)
            .HasColumnName("GAME_ID")
            .IsRequired();

        builder.Property(uw => uw.added_at)
            .HasColumnName("ADD_AT");
    }
}