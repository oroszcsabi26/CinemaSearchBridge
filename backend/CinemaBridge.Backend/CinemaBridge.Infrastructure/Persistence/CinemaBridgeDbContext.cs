using CinemaBridge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CinemaBridge.Infrastructure.Persistence
{
    public class CinemaBridgeDbContext : DbContext
    {
        public CinemaBridgeDbContext(DbContextOptions<CinemaBridgeDbContext> options)
            : base(options)
        {
        }

        public DbSet<SearchAuditEntry> SearchAuditEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SearchAuditEntry>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.RequestedTitle)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(x => x.SelectedApi)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(x => x.RequestedAtUtc)
                    .IsRequired();

                entity.Property(x => x.ResultCount)
                    .IsRequired();

                entity.Property(x => x.ServedFromCache)
                    .IsRequired();

                entity.HasIndex(x => x.RequestedAtUtc);

                entity.HasIndex(x => new
                {
                    x.RequestedTitle,
                    x.SelectedApi
                });
            });
        }
    }
}