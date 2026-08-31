using Microsoft.VisualStudio.TestTools.UnitTesting;
using TelemetryCore;

namespace TelemetryCore.Tests
{
    [TestClass]
    public class TelemetryProcessorTests
    {
        private ITelemetryProcessor _processor;

        [TestInitialize]
        public void Setup()
        {
            _processor = new TelemetryProcessor();
        }

        [TestMethod]
        public void EvaluateRisk_ShouldReturnEmergencyBrake_WhenDistanceIsCritical()
        {
            // distance: 3.0, speed: 60.0
            var result = _processor.EvaluateRisk(3.0, 60.0);
            Assert.AreEqual("EmergencyBrake", result);
        }

        [TestMethod]
        public void EvaluateRisk_ShouldReturnSafe_WhenDistanceIsLarge()
        {
            // distance: 30.0, speed: 50.0
            var result = _processor.EvaluateRisk(30.0, 50.0);
            Assert.AreEqual("Safe", result);
        }

        [TestMethod]
        public void EvaluateRisk_ShouldReturnIdle_WhenSpeedIsZero()
        {
            // distance: 2.0, speed: 0.0
            var result = _processor.EvaluateRisk(2.0, 0.0);
            Assert.AreEqual("Idle", result);
        }
    }
}