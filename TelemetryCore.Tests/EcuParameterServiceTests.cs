using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TelemetryCore.Ecu;

namespace TelemetryCore.Tests
{
    [TestClass]
    public class EcuParameterServiceTests
    {
        private EcuParameterService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new EcuParameterService(new InMemoryParameterRepository(), new ParameterValidator());
            _service.Add(new StringParameter("SW Version", 0x1000, 8, "1234"));
            _service.Add(new StringParameter("HW Version", 0x1008, 8, "5678"));
            _service.Add(new IntegerParameter("Max Speed", 0x1010, 2, "180"));
        }

        private string ValueOf(string name)
        {
            return _service.GetAll().Single(p => p.Name == name).Value;
        }

        [TestMethod]
        public void Add_ValidParameter_IsStoredInAddressOrder()
        {
            OperationResult result = _service.Add(new BooleanParameter("ABS Enabled", 0x0500, 1, "true"));

            Assert.IsTrue(result.Success);
            Assert.AreEqual("ABS Enabled", _service.GetAll().First().Name);
        }

        [DataTestMethod]
        [DataRow("", 0x2000u, 4, "abc", "Name is required")]
        [DataRow("A=B", 0x2000u, 4, "abc", "Name cannot contain")]
        [DataRow("New", 0x2000u, 4, "", "Value is required")]
        [DataRow("New", 0x2000u, 0, "abc", "Length must be at least 1")]
        [DataRow("New", 0x2000u, 2, "abc", "needs 3 bytes")]
        [DataRow("New", 0xFFFFFFFFu, 4, "abc", "past the end")]
        [DataRow("sw version", 0x2000u, 4, "abc", "already exists")]
        [DataRow("New", 0x1007u, 1, "a", "Memory overlap with 'SW Version'")]
        public void Add_InvalidParameter_IsRejected(string name, uint start, int length, string value, string expectedError)
        {
            OperationResult result = _service.Add(new StringParameter(name, start, length, value));

            Assert.IsFalse(result.Success);
            StringAssert.Contains(string.Join("\n", result.Errors), expectedError);
            Assert.AreEqual(3, _service.GetAll().Count);
        }

        [TestMethod]
        public void Update_DoesNotReportConflictWithItself()
        {
            OperationResult result = _service.Update("SW Version", new StringParameter("SW Version", 0x1000, 8, "2000"));

            Assert.IsTrue(result.Success);
            Assert.AreEqual("2000", ValueOf("SW Version"));
        }

        [TestMethod]
        public void Update_CanRename()
        {
            OperationResult result = _service.Update("SW Version", new StringParameter("Software", 0x1000, 8, "1234"));

            Assert.IsTrue(result.Success);
            Assert.IsFalse(_service.GetAll().Any(p => p.Name == "SW Version"));
            Assert.AreEqual(3, _service.GetAll().Count);
        }

        [TestMethod]
        public void Update_OverlapWithAnotherParameter_KeepsTheOldVersion()
        {
            OperationResult result = _service.Update("SW Version", new StringParameter("SW Version", 0x1000, 9, "9"));

            Assert.IsFalse(result.Success);
            Assert.AreEqual("1234", ValueOf("SW Version"));
        }

        [TestMethod]
        public void Delete_RemovesParameter_AndFailsTheSecondTime()
        {
            Assert.IsTrue(_service.Delete("SW Version").Success);
            Assert.IsFalse(_service.Delete("SW Version").Success);
            Assert.AreEqual(2, _service.GetAll().Count);
        }

        [TestMethod]
        public void ParametersChanged_IsRaisedOnlyForSuccessfulChanges()
        {
            int count = 0;
            _service.ParametersChanged += (sender, e) => count++;

            _service.Delete("SW Version");
            _service.Delete("Missing");

            Assert.AreEqual(1, count);
        }

        [TestMethod]
        public void ImportValues_AcceptsSemicolonsNewLinesAndComments()
        {
            OperationResult result = _service.ImportValues("# comment\r\nsw version = 1; HW Version = a=b ;\r\n\r\nMax Speed=200");

            Assert.IsTrue(result.Success, string.Join("\n", result.Errors));
            Assert.AreEqual("1", ValueOf("SW Version"));
            Assert.AreEqual("a=b", ValueOf("HW Version"));
            Assert.AreEqual("200", ValueOf("Max Speed"));
        }

        [DataTestMethod]
        [DataRow("", "file is empty")]
        [DataRow("# only a comment", "does not contain any parameter")]
        [DataRow("HW Version", "Line 1: 'HW Version' is not in the format")]
        [DataRow("= 5", "name is missing")]
        [DataRow("HW Version =", "has no value")]
        [DataRow("HW Version = 1\nHW Version = 2", "Line 2: 'HW Version' appears more than once")]
        [DataRow("Engine Temp = 90", "unknown parameter 'Engine Temp'")]
        [DataRow("HW Version = 123456789", "needs 9 bytes")]
        [DataRow("Max Speed = fast", "not a valid integer")]
        public void ImportValues_InvalidText_ReportsError(string text, string expectedError)
        {
            OperationResult result = _service.ImportValues(text);

            Assert.IsFalse(result.Success);
            StringAssert.Contains(string.Join("\n", result.Errors), expectedError);
        }

        [TestMethod]
        public void ImportValues_OneBadEntry_ChangesNothing()
        {
            OperationResult result = _service.ImportValues("SW Version = 9999; Max Speed = fast");

            Assert.IsFalse(result.Success);
            Assert.AreEqual("1234", ValueOf("SW Version"));
        }

        [TestMethod]
        public void ImportValuesFromFile_ReadsRealFile()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "SW Version = 42");

                Assert.IsTrue(_service.ImportValuesFromFile(path).Success);
                Assert.AreEqual("42", ValueOf("SW Version"));
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void ImportValuesFromFile_MissingFile_ReportsErrorInsteadOfThrowing()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            Assert.IsFalse(_service.ImportValuesFromFile(path).Success);
        }
    }
}
