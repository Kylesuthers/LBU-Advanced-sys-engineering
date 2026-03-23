using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyWhile"/>.
    /// </summary>
    [TestClass]
    public class MyWhileTests : TestBase
    {
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        [TestMethod]
        public void Execute_SkipsBody_WhenConditionIsFalse()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);

            var whileCmd = new MyWhile();
            whileCmd.Set(program, "1 > 2");

            var assign = new MyAssign();
            assign.Set(program, "x = 10");

            var end = new MyEnd();
            end.Set(program, "");

            program.Add(whileCmd);
            program.Add(assign);
            program.Add(end);

            program.Run();

            Assert.IsFalse(MyVariables.Exists("x"));
        }

        [TestMethod]
        public void EvaluateCondition_ReturnsTrue_ForValidTrueCondition()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var whileCmd = new MyWhile();

            whileCmd.Set(program, "5 >= 5");

            Assert.IsTrue(whileCmd.EvaluateCondition());
        }

        [TestMethod]
        public void Set_ThrowsException_WhenConditionIsMissing()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var cmd = new MyWhile();

            Assert.ThrowsException<CommandException>(() =>
            {
                cmd.Set(program, "");
            });
        }
    }
}