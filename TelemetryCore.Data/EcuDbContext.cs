using Microsoft.EntityFrameworkCore;

namespace TelemetryCore.Data
{
    /// <summary>The Entity Framework Core view of the database: one table, Parameters.</summary>
    public class EcuDbContext : DbContext
    {
        public EcuDbContext(DbContextOptions<EcuDbContext> options) : base(options)
        {
        }

        public DbSet<ParameterRecord> Parameters => Set<ParameterRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var parameter = modelBuilder.Entity<ParameterRecord>();
            parameter.ToTable("Parameters");

            // The name is the key. NOCASE makes "SW Version" and "sw version" the same name,
            // exactly like the Dictionary with OrdinalIgnoreCase in InMemoryParameterRepository.
            parameter.HasKey(p => p.Name);
            parameter.Property(p => p.Name).UseCollation("NOCASE");

            // Stored as text ("Integer"), not as a number: the table stays readable,
            // and reordering the enum later cannot change the meaning of old rows.
            parameter.Property(p => p.Type).HasConversion<string>();

            // The validation never accepts an empty value, so the database refuses NULL too.
            parameter.Property(p => p.Value).IsRequired();

            // GetAll() sorts by address, so the column has an index.
            parameter.HasIndex(p => p.StartAddress);
        }
    }
}
