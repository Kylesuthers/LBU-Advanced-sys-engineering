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
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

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

        [TestMethod]
        public void Set_ThrowsException_WhenConditionIsMissing()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));
            var cmd = new MyIf();

            Assert.ThrowsException<CommandException>(() => cmd.Set(program, " "));
        }
    }
}