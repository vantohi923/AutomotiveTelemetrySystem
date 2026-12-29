using System;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TelemetryCore.Data;
using TelemetryCore.Ecu;

namespace TelemetryCore.Tests
{
    /// <summary>
    /// The SQLite repository must behave exactly like the in-memory one.
    /// Every test uses its own database file, deleted at the end.
    /// </summary>
    [TestClass]
    public class SqliteParameterRepositoryTests
    {
        private string _databasePath;
        private SqliteParameterRepository _repository;

        [TestInitialize]
        public void Setup()
        {
            _databasePath = Path.Combine(Path.GetTempPath(), $"ecu-test-{Guid.NewGuid():N}.db");
            _repository = new SqliteParameterRepository(_databasePath);
        }

        [TestCleanup]
        public void Cleanup()
        {
            // SQLite keeps connections open in a pool; they must be closed before the file can be deleted.
            SqliteConnection.ClearAllPools();
            File.Delete(_databasePath);
        }

        [TestMethod]
        public void Add_ThenGetAll_ReturnsTheSameDataAndType()
        {
            _repository.Add(new IntegerParameter("Max Speed", 0x1020, 2, "180"));

            EcuParameter stored = _repository.GetAll().Single();

            Assert.IsInstanceOfType(stored, typeof(IntegerParameter));
            Assert.AreEqual("Max Speed", stored.Name);
            Assert.AreEqual(0x1020u, stored.StartAddress);
            Assert.AreEqual(2, stored.Length);
            Assert.AreEqual("180", stored.Value);
        }

        [TestMethod]
        public void GetAll_IsOrderedByAddress()
        {
            _repository.Add(new StringParameter("Second", 0x2000, 4, "b"));
            _repository.Add(new BooleanParameter("First", 0x1000, 1, "true"));

            CollectionAssert.AreEqual(new[] { "First", "Second" }, _repository.GetAll().Select(p => p.Name).ToArray());
        }

        [TestMethod]
        public void Find_IgnoresCase_AndReturnsNullWhenMissing()
        {
            _repository.Add(new StringParameter("SW Version", 0x1000, 8, "1234"));

            Assert.AreEqual("SW Version", _repository.Find("sw version").Name);
            Assert.IsNull(_repository.Find("Missing"));
        }

        [TestMethod]
        public void Add_SameNameWithOtherCase_IsRefusedByTheDatabase()
        {
            _repository.Add(new StringParameter("SW Version", 0x1000, 8, "1234"));

            Assert.ThrowsException<Microsoft.EntityFrameworkCore.DbUpdateException>(
                () => _repository.Add(new StringParameter("sw version", 0x2000, 8, "1")));
        }

        [TestMethod]
        public void Remove_ReturnsTrueOnlyWhenSomethingWasDeleted()
        {
            _repository.Add(new StringParameter("SW Version", 0x1000, 8, "1234"));

            Assert.IsTrue(_repository.Remove("SW VERSION"));
            Assert.IsFalse(_repository.Remove("SW Version"));
            Assert.AreEqual(0, _repository.GetAll().Count);
        }

        [TestMethod]
        public void Data_SurvivesANewRepositoryOnTheSameFile()
        {
            _repository.Add(new StringParameter("SW Version", 0x1000, 8, "1234"));

            // Like closing and reopening the application.
            var reopened = new SqliteParameterRepository(_databasePath);

            Assert.AreEqual("1234", reopened.Find("SW Version").Value);
        }

        [TestMethod]
        public void Service_UpdateAndImport_WorkOnTheDatabase()
        {
            // The service and the validation run unchanged on top of SQLite.
            var service = new EcuParameterService(_repository, new ParameterValidator());
            service.Add(new StringParameter("SW Version", 0x1000, 8, "1234"));
            service.Add(new StringParameter("HW Version", 0x1008, 8, "5678"));

            OperationResult update = service.Update("SW Version", new StringParameter("SW Version", 0x1000, 8, "2000"));
            OperationResult import = service.ImportValues("HW Version = 9999");

            Assert.IsTrue(update.Success, string.Join("\n", update.Errors));
            Assert.IsTrue(import.Success, string.Join("\n", import.Errors));
            Assert.AreEqual("2000", _repository.Find("SW Version").Value);
            Assert.AreEqual("9999", _repository.Find("HW Version").Value);
        }
    }
}
