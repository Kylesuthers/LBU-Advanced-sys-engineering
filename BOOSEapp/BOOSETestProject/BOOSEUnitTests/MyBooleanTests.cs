using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyBoolean"/>.
    /// </summary>
    [TestClass]
    public class MyBooleanTests : TestBase
    {
        /// <summary>
        /// Verifies that a true boolean expression stores 1.
        /// </summary>
        [TestMethod]
        public void Execute_StoresOne_WhenExpressionIsTrue()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));
            var cmd = new MyBoolean();

            cmd.Set(program, "flag = true");
            cmd.Execute();

            Assert.AreEqual(1d, MyVariables.Get("flag"));
        }
    }
}
