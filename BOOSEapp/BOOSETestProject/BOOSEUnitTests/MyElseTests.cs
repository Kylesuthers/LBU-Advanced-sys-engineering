using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyElse"/>.
    /// </summary>
    [TestClass]
    public class MyElseTests : TestBase
    {
        /// <summary>
        /// Verifies that ELSE skips to the matching ENDIF when the IF branch has already run.
        /// </summary>
        [TestMethod]
        public void Execute_SkipsElseBody_WhenIfBranchRuns()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));

            var ifCmd = new MyIf();
            ifCmd.Set(program, "1 = 1");

            var assignIf = new MyAssign();
            assignIf.Set(program, "x = 1");

            var elseCmd = new MyElse();
            elseCmd.Set(program, "");

            var assignElse = new MyAssign();
            assignElse.Set(program, "x = 2");

            var endIf = new MyEndIf();
            endIf.Set(program, "");

            program.Add(ifCmd);
            program.Add(assignIf);
            program.Add(elseCmd);
            program.Add(assignElse);
            program.Add(endIf);

            program.Run();

            Assert.AreEqual(1d, MyVariables.Get("x"));
        }
    }
}
