using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyVariables"/>.
    /// </summary>
    [TestClass]
    public class MyVariablesTests : TestBase
    {
        /// <summary>
        /// Clears the global variable store before each test.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        /// <summary>
        /// Verifies that a value set in <see cref="MyVariables"/> can be read back correctly.
        /// </summary>
        [TestMethod]
        public void SetAndGet_ValueIsStored()
        {
            MyVariables.Set("x", 10);

            Assert.AreEqual(10d, MyVariables.Get("x"));
        }

        /// <summary>
        /// Verifies that checking existence for an unknown variable returns false.
        /// </summary>
        [TestMethod]
        public void Exists_ReturnsFalse_WhenVariableMissing()
        {
            Assert.IsFalse(MyVariables.Exists("missing"));
        }

        /// <summary>
        /// Verifies that clearing variables removes all stored entries.
        /// </summary>
        [TestMethod]
        public void Clear_RemovesAllVariables()
        {
            MyVariables.Set("a", 1);
            MyVariables.Set("b", 2);

            MyVariables.Clear();

            Assert.IsFalse(MyVariables.Exists("a"));
            Assert.IsFalse(MyVariables.Exists("b"));
            Assert.AreEqual(0, MyVariables.All.Count);
        }

        /// <summary>
        /// Verifies that variable names are trimmed and treated case-insensitively.
        /// </summary>
        [TestMethod]
        public void Names_AreTrimmedAndCaseInsensitive()
        {
            MyVariables.Set("  Score  ", 5);

            Assert.IsTrue(MyVariables.Exists("score"));
            Assert.AreEqual(5d, MyVariables.Get("SCORE"));
        }
    }
}
