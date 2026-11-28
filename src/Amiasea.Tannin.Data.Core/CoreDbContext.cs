using Microsoft.EntityFrameworkCore;
using Amiasea.Tannin.Data.Core.Entity;
using Amiasea.Tannin.Data.Common;

namespace Amiasea.Tannin.Data.Core;

public class CoreDbContext(DbContextOptions<CoreDbContext> options)
		: DataDbContext(options)
{
	public DbSet<Product> Products => Set<Product>();

	public DbSet<Cart> Carts => Set<Cart>();

	public DbSet<CartItem> CartItems => Set<CartItem>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.HasDefaultSchema("core");

		modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoreDbContext).Assembly);
	}
}