using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyCast"/>.
    /// </summary>
    [TestClass]
    public class MyCastTests : TestBase
    {
        /// <summary>
        /// Verifies that the command can be created and invoked without error.
        /// </summary>
        [TestMethod]
        public void SetAndExecute_DoNotThrow()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));
            var cmd = new MyCast();

            cmd.Set(program, "value");
            cmd.Execute();

            Assert.IsNotNull(cmd);
        }
    }
}
