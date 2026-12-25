using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TelemetryCore.Ecu;

namespace TelemetryCore.Tests
{
    [TestClass]
    public class OverlapDetectorTests
    {
        // The first parameter always uses the bytes 100..109 (start 100, length 10).
        [DataTestMethod]
        [DataRow(200u, 10, false, DisplayName = "1. Far apart")]
        [DataRow(110u, 10, false, DisplayName = "2. Adjacent, right after")]
        [DataRow(90u, 10, false, DisplayName = "3. Adjacent, right before")]
        [DataRow(109u, 10, true, DisplayName = "4. Only the last byte is shared")]
        [DataRow(91u, 10, true, DisplayName = "5. Only the first byte is shared")]
        [DataRow(100u, 10, true, DisplayName = "6. Same address and length")]
        [DataRow(103u, 2, true, DisplayName = "7. Second is inside the first")]
        [DataRow(50u, 100, true, DisplayName = "8. First is inside the second")]
        public void AreOverlapping_ReturnsExpectedResult(uint start, int length, bool expected)
        {
            var first = new StringParameter("A", 100, 10, "x");
            var second = new StringParameter("B", start, length, "x");

            Assert.AreEqual(expected, OverlapDetector.AreOverlapping(first, second));
            // The order of the arguments must not matter.
            Assert.AreEqual(expected, OverlapDetector.AreOverlapping(second, first));
        }

        [TestMethod]
        public void AreOverlapping_AtTheEndOfAddressSpace_DoesNotOverflow()
        {
            var first = new StringParameter("A", uint.MaxValue, 4, "x");
            var second = new StringParameter("B", 0, 4, "x");

            Assert.IsFalse(OverlapDetector.AreOverlapping(first, second));
        }

        [TestMethod]
        public void AreOverlapping_NullParameter_Throws()
        {
            var parameter = new StringParameter("A", 0, 1, "x");

            Assert.ThrowsException<ArgumentNullException>(() => OverlapDetector.AreOverlapping(null, parameter));
        }
    }
}
