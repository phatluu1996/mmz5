using NUnit.Framework;

namespace MMZ5.Tests
{
    /// <summary>Checks when two taps count as a dash.</summary>
    public sealed class DoubleTapDetectorTests
    {
        DoubleTapDetector detector;

        [SetUp]
        public void SetUp() => detector = new DoubleTapDetector(0.25f);

        [Test]
        public void TwoQuickTapsCount()
        {
            Assert.IsFalse(detector.Update(1, 0f));
            detector.Update(0, 0.05f);
            Assert.IsTrue(detector.Update(1, 0.15f));
            Assert.AreEqual(1, detector.HeldDirection);
        }

        [Test]
        public void SlowTapsDoNotCount()
        {
            detector.Update(1, 0f);
            detector.Update(0, 0.1f);
            Assert.IsFalse(detector.Update(1, 0.5f));
        }

        [Test]
        public void OppositeTapsDoNotCount()
        {
            detector.Update(1, 0f);
            detector.Update(0, 0.05f);
            Assert.IsFalse(detector.Update(-1, 0.1f));
        }

        [Test]
        public void HoldingDoesNotCount()
        {
            detector.Update(1, 0f);
            Assert.IsFalse(detector.Update(1, 0.1f));
        }

        [Test]
        public void ReleasingEndsTheHold()
        {
            TwoQuickTapsCount();
            detector.Update(0, 0.4f);
            Assert.AreEqual(0, detector.HeldDirection);
        }

        [Test]
        public void ThirdTapDoesNotDashAgain()
        {
            TwoQuickTapsCount();
            detector.Update(0, 0.2f);
            Assert.IsFalse(detector.Update(1, 0.25f));
        }
    }
}
