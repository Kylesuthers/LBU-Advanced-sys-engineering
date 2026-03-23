using System;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyExpressions"/>.
    /// </summary>
    [TestClass]
    public class MyExpressionsTests : TestBase
    {
        /// <summary>
        /// Clears shared variables before each test.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        /// <summary>
        /// Verifies that a number literal evaluates to the same value.
        /// </summary>
        [TestMethod]
        public void Evaluate_NumberLiteral_ReturnsSameValue()
        {
            var result = MyExpressions.Evaluate("10");

            Assert.AreEqual(10d, result);
        }

        /// <summary>
        /// Verifies that basic arithmetic is evaluated correctly.
        /// </summary>
        [TestMethod]
        public void Evaluate_BasicArithmetic_ReturnsExpectedValue()
        {
            var result = MyExpressions.Evaluate("2 + 3 * 4");

            Assert.AreEqual(14d, result);
        }

        /// <summary>
        /// Verifies that variables are replaced and used during evaluation.
        /// </summary>
        [TestMethod]
        public void Evaluate_UsesVariables_ReturnsExpectedValue()
        {
            MyVariables.Set("x", 7);

            var result = MyExpressions.Evaluate("x + 3");

            Assert.AreEqual(10d, result);
        }

        /// <summary>
        /// Verifies that an invalid expression throws an exception.
        /// </summary>
        [TestMethod]
        public void Evaluate_InvalidExpression_ThrowsException()
        {
            Assert.ThrowsException<Exception>(() =>
            {
                _ = MyExpressions.Evaluate("5 +");
            });
        }

        /// <summary>
        /// Verifies that an empty expression throws an exception.
        /// </summary>
        [TestMethod]
        public void Evaluate_EmptyExpression_ThrowsException()
        {
            Assert.ThrowsException<Exception>(() =>
            {
                _ = MyExpressions.Evaluate("");
            });
        }
    }
}