using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyCommand"/>.
    /// </summary>
    [TestClass]
    public class MyCommandTests : TestBase
    {
        private sealed class TestCommand : MyCommand
        {
            public override void Set(StoredProgram program, string paramList)
            {
                base.Set(program, paramList);
            }

            public override void Execute()
            {
            }

            public override void CheckParameters(string[] parameter)
            {
            }
        }

        /// <summary>
        /// Verifies that flow control can disable command execution.
        /// </summary>
        [TestMethod]
        public void CanRun_ReturnsFalse_WhenFlowIsSkipped()
        {
            var command = new TestCommand();

            MyFlow.Skip = true;

            try
            {
                Assert.IsFalse(command.CanRun);
            }
            finally
            {
                MyFlow.Skip = false;
            }
        }
    }
}
