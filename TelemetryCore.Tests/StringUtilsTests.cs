using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TelemetryCore.Utils;

namespace TelemetryCore.Tests
{
    [TestClass]
    public class StringUtilsTests
    {
        [DataTestMethod]
        [DataRow("programming", "progamin")]
        [DataRow("abc", "abc")]
        [DataRow("aaaa", "a")]
        [DataRow("aAbB", "aAbB")]
        [DataRow("", "")]
        public void RemoveDuplicates_KeepsFirstOccurrenceAndOrder(string input, string expected)
        {
            Assert.AreEqual(expected, StringUtils.RemoveDuplicates(input));
        }

        [TestMethod]
        public void RemoveDuplicates_Null_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => StringUtils.RemoveDuplicates(null));
        }
    }
}
