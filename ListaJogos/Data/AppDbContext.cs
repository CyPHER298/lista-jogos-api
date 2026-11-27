using ListaJogosDeals.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace ListaJogosDeals.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<UserWishlist> UserWishlists { get; set; }
    public DbSet<Price> Prices { get; set; }
}