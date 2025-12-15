using Microsoft.EntityFrameworkCore;
using TVMaze.Data.Entities;

namespace TVMaze.Data;

public class TvMazeDbContext : DbContext
{
    public TvMazeDbContext(DbContextOptions<TvMazeDbContext> options) : base(options)
    {
    }

    public DbSet<Show> Shows => Set<Show>();
    public DbSet<Episode> Episodes => Set<Episode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Show entity
        modelBuilder.Entity<Show>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ShowId).IsRequired();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(500);
            
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.ShowId);
            entity.HasIndex(e => e.Updated);
        });

        // Configure Episode entity
        modelBuilder.Entity<Episode>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EpisodeId).IsRequired();
            entity.Property(e => e.ShowId).IsRequired();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(500);
            
            // Index for querying by show
            entity.HasIndex(e => e.ShowId);
            
            // Configure relationship
            entity.HasOne(e => e.Show)
                .WithMany(s => s.Episodes)
                .HasForeignKey(e => e.ShowId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
