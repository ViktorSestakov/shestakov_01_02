using Microsoft.VisualStudio.TestTools.UnitTesting;
using Shestakov_01_02;
using System;

namespace Testiki
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            var pc = new Computer("i5", 4400, 16000);
            double q = pc.Q_schet();
            Assert.AreEqual(0.1375, q);
        }

        [TestMethod]
        public void TestMethod2()
        {
            var vin = new Vinchester("i7", 5000, 32000, -1500);
            double q = vin.Qp();
            Assert.AreEqual(0, q);
        }

        [TestMethod]
        public void TestMethod3()
        {
            var vin = new Vinchester("i7", 5000, 32000, 1500);
            double q = vin.Qp();
            Assert.AreEqual(1200.078125, q);
        }

        [TestMethod]
        public void TestMethod4()
        {
            var vin = new Vinchester("i7", 5000, 32000, 1800);
            double q = vin.Qp();
            Assert.AreEqual(-899.921875, q);
        }
    }
}
