using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyEnd"/>.
    /// </summary>
    [TestClass]
    public class MyEndTests : TestBase
    {
        /// <summary>
        /// Verifies that END can execute without error when no matching WHILE exists.
        /// </summary>
        [TestMethod]
        public void Execute_DoesNotThrow_WhenNoWhileLoopIsPresent()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));
            var cmd = new MyEnd();

            cmd.Set(program, "");
            cmd.Execute();

            Assert.IsNotNull(cmd);
        }
    }
}
