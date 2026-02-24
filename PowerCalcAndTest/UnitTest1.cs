using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using PowerCalc;

namespace PowerCalcAndTest
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestPositiveExponent()
        {
            var Calc = new PowerCalculator();
            Assert.AreEqual(8, Calc.CalculatePower(2, 3));
        }

        [TestMethod]
        public void TestZeroExponent()
        {
            var Calc = new PowerCalculator();
            Assert.AreEqual(1, Calc.CalculatePower(5, 0));
        }

        [TestMethod]
        public void TestZeroBasePositiveExponent()
        {
            var Calc = new PowerCalculator();
            Assert.AreEqual(0, Calc.CalculatePower(0, 5));
        }

        [TestMethod]
        public void TestZeroBaseZeroExponent()
        {
            var Calc = new PowerCalculator();
            Assert.AreEqual(1, Calc.CalculatePower(0, 0));
        }

        [TestMethod]
        public void TestOneBaseAnyExponent()
        {
            var Calc = new PowerCalculator();
            Assert.AreEqual(1, Calc.CalculatePower(1, 100));
        }

        [TestMethod]
        public void TestNegativeBaseEvenExponent()
        {
            var Calc = new PowerCalculator();
            Assert.AreEqual(1, Calc.CalculatePower(-3, 4));
        }


    }
}
