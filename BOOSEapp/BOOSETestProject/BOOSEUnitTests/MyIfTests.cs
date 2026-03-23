using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyIf"/>.
    /// </summary>
    [TestClass]
    public class MyIfTests : TestBase
    {
        /// <summary>
        /// Clears global variables before each test.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        /// <summary>
        /// Verifies that IF skips enclosed commands when the condition is false.
        /// </summary>
        [TestMethod]
        public void Execute_SkipsBody_WhenConditionIsFalse()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));

            var ifCmd = new MyIf();
            ifCmd.Set(program, "1 > 2");

            var assign = new MyAssign();
            assign.Set(program, "x = 10");

            var end = new MyEnd();
            end.Set(program, "");

            program.Add(ifCmd);
            program.Add(assign);
            program.Add(end);

            program.Run();

            Assert.IsFalse(MyVariables.Exists("x"));
        }

        /// <summary>
        /// Verifies that IF runs enclosed commands when the condition is true.
        /// </summary>
        [TestMethod]
        public void Execute_RunsBody_WhenConditionIsTrue()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));

            var ifCmd = new MyIf();
            ifCmd.Set(program, "2 > 1");

            var assign = new MyAssign();
            assign.Set(program, "x = 10");

            var end = new MyEnd();
            end.Set(program, "");

            program.Add(ifCmd);
            program.Add(assign);
            program.Add(end);

            program.Run();

            Assert.AreEqual(10d, MyVariables.Get("x"));
        }

        /// <summary>
        /// Verifies that setting IF without a condition throws a <see cref="CommandException"/>.
        /// </summary>
        [TestMethod]
        public void Set_ThrowsException_WhenConditionIsMissing()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));
            var cmd = new MyIf();

            Assert.ThrowsException<CommandException>(() => cmd.Set(program, " "));
        }
    }
}