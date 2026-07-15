using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyFlow"/>.
    /// </summary>
    [TestClass]
    public class MyFlowTests : TestBase
    {
        /// <summary>
        /// Verifies that the skip flag can be toggled.
        /// </summary>
        [TestMethod]
        public void Skip_CanBeSetAndReset()
        {
            MyFlow.Skip = true;
            Assert.IsTrue(MyFlow.Skip);

            MyFlow.Skip = false;
            Assert.IsFalse(MyFlow.Skip);
        }
    }
}
