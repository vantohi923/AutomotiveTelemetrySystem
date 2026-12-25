using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TelemetryCore.Ecu;

namespace TelemetryCore.Tests
{
    [TestClass]
    public class ParameterValueTests
    {
        [DataTestMethod]
        [DataRow(ParameterType.String, 4, "1234", true)]
        [DataRow(ParameterType.String, 4, "12345", false)]
        [DataRow(ParameterType.String, 10, "mașină", false)]
        [DataRow(ParameterType.Integer, 1, "127", true)]
        [DataRow(ParameterType.Integer, 1, "128", false)]
        [DataRow(ParameterType.Integer, 1, "-128", true)]
        [DataRow(ParameterType.Integer, 1, "-129", false)]
        [DataRow(ParameterType.Integer, 8, "9223372036854775807", true)]
        [DataRow(ParameterType.Integer, 8, "-9223372036854775808", true)]
        [DataRow(ParameterType.Integer, 3, "1", false)]
        [DataRow(ParameterType.Integer, 4, "12.5", false)]
        [DataRow(ParameterType.Boolean, 1, "true", true)]
        [DataRow(ParameterType.Boolean, 1, "False", true)]
        [DataRow(ParameterType.Boolean, 1, "yes", false)]
        [DataRow(ParameterType.Boolean, 2, "true", false)]
        public void GetValueErrors_ChecksTheRulesOfEachType(ParameterType type, int length, string value, bool valid)
        {
            EcuParameter parameter = EcuParameterFactory.Create(type, "P", 0, length, value);

            Assert.AreEqual(type, parameter.Type);
            Assert.AreEqual(valid, !parameter.GetValueErrors().Any());
        }

        [DataTestMethod]
        [DataRow("0x1000", true, 4096u)]
        [DataRow("4096", true, 4096u)]
        [DataRow(" 0XFFFFFFFF ", true, uint.MaxValue)]
        [DataRow("0x100000000", false, 0u)]
        [DataRow("-1", false, 0u)]
        [DataRow("0x", false, 0u)]
        [DataRow("", false, 0u)]
        [DataRow(null, false, 0u)]
        public void AddressParser_AcceptsHexAndDecimal(string text, bool valid, uint expected)
        {
            uint address;

            Assert.AreEqual(valid, AddressParser.TryParse(text, out address));
            Assert.AreEqual(expected, address);
        }
    }
}
