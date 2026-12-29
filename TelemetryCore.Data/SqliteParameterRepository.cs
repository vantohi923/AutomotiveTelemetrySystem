using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TelemetryCore.Ecu;

namespace TelemetryCore.Data
{
    /// <summary>
    /// Keeps the parameters in a SQLite file, so they survive closing the application.
    /// It implements the same interface as InMemoryParameterRepository, so the service,
    /// the validation and the UI did not change: only one line in Program.cs.
    /// </summary>
    public class SqliteParameterRepository : IParameterRepository
    {
        private readonly DbContextOptions<EcuDbContext> _options;

        public SqliteParameterRepository(string databasePath)
        {
            _options = new DbContextOptionsBuilder<EcuDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;

            // Creates the file and the table the first time. Enough for one table;
            // with a changing schema, EF Core migrations would be the next step.
            using (var db = new EcuDbContext(_options))
            {
                db.Database.EnsureCreated();
            }
        }

        public List<EcuParameter> GetAll()
        {
            // A short-lived DbContext per operation: no state is kept between calls.
            using (var db = new EcuDbContext(_options))
            {
                return db.Parameters
                    .AsNoTracking()
                    .OrderBy(p => p.StartAddress)
                    .AsEnumerable()
                    .Select(ToParameter)
                    .ToList();
            }
        }

        public EcuParameter Find(string name)
        {
            using (var db = new EcuDbContext(_options))
            {
                // The comparison uses the column collation (NOCASE), so the case does not matter.
                ParameterRecord record = db.Parameters.AsNoTracking().FirstOrDefault(p => p.Name == name);
                return record == null ? null : ToParameter(record);
            }
        }

        public void Add(EcuParameter parameter)
        {
            using (var db = new EcuDbContext(_options))
            {
                db.Parameters.Add(ToRecord(parameter));
                db.SaveChanges();
            }
        }

        public bool Remove(string name)
        {
            using (var db = new EcuDbContext(_options))
            {
                // One DELETE statement, without loading the row first.
                return db.Parameters.Where(p => p.Name == name).ExecuteDelete() > 0;
            }
        }

        private static EcuParameter ToParameter(ParameterRecord record)
        {
            // The factory picks StringParameter, IntegerParameter or BooleanParameter.
            return EcuParameterFactory.Create(record.Type, record.Name, record.StartAddress, record.Length, record.Value);
        }

        private static ParameterRecord ToRecord(EcuParameter parameter)
        {
            return new ParameterRecord
            {
                Name = parameter.Name,
                StartAddress = parameter.StartAddress,
                Length = parameter.Length,
                Value = parameter.Value,
                Type = parameter.Type
            };
        }
    }
}
