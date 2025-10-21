using Microsoft.EntityFrameworkCore;

namespace cassini.EF;

/// <summary>
/// 🗄️ Database context for Cassini mission observation data
/// </summary>
public class CassiniContext : DbContext
{
	public CassiniContext(DbContextOptions<CassiniContext> options) : base(options)
	{
	}

	public DbSet<Observation> Observations { get; set; }
	public DbSet<Team> Teams { get; set; }
	public DbSet<Target> Targets { get; set; }
	public DbSet<SpassType> SpassTypes { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// Configure indexes for common query patterns
		modelBuilder.Entity<Observation>()
			.HasIndex(o => o.Date);

		modelBuilder.Entity<Observation>()
			.HasIndex(o => o.Team);

		modelBuilder.Entity<Observation>()
			.HasIndex(o => o.Target);

		modelBuilder.Entity<Observation>()
			.HasIndex(o => o.SpassType);
	}
}
