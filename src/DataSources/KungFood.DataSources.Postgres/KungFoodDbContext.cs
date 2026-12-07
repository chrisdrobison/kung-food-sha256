using KungFood.DataSources.Postgres.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KungFood.DataSources.Postgres;

public class KungFoodDbContext(DbContextOptions<KungFoodDbContext> options)
    : IdentityUserContext<AccountUser, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .HasPostgresExtension("pg_trgm")
            .HasPostgresExtension("unaccent")
            .HasPostgresExtension("citext")
            .HasPostgresExtension("vector");

        modelBuilder.Ignore<IdentityUserLogin<Guid>>();
        modelBuilder.Ignore<IdentityUserToken<Guid>>();

        modelBuilder.Entity<AccountUser>(account =>
        {
            account.ToTable("Accounts");
            account.Property(a => a.DisplayName).HasMaxLength(100);
            account.HasIndex(a => a.NormalizedEmail).HasDatabaseName("EmailIndex").IsUnique();
        });
        modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("AccountClaims");
        modelBuilder.Entity<IdentityUserPasskey<Guid>>().ToTable("AccountPasskeys");
    }
}
