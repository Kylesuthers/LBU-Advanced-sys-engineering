using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyVariable"/>.
    /// </summary>
    [TestClass]
    public class MyVariableTests : TestBase
    {
        private sealed class TestVariable : MyVariable
        {
            public TestVariable(string name) : base(name)
            {
            }
        }

        /// <summary>
        /// Verifies that the base class stores the supplied name.
        /// </summary>
        [TestMethod]
        public void Constructor_StoresName()
        {
            var variable = new TestVariable("radius");

            Assert.AreEqual("radius", variable.Name);
        }
    }
}
