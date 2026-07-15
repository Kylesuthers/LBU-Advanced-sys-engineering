using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyEndIf"/>.
    /// </summary>
    [TestClass]
    public class MyEndIfTests : TestBase
    {
        /// <summary>
        /// Verifies that ENDIF can be set and executed without error.
        /// </summary>
        [TestMethod]
        public void Execute_DoesNotThrow()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));
            var cmd = new MyEndIf();

            cmd.Set(program, "");
            cmd.Execute();

            Assert.IsNotNull(cmd);
        }
    }
}
