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
        /// <summary>
        /// Clears global variables before each test.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        /// <summary>
        /// Verifies that WHILE skips enclosed commands when the condition is false.
        /// </summary>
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

        /// <summary>
        /// Verifies that condition evaluation returns true for a valid true expression.
        /// </summary>
        [TestMethod]
        public void EvaluateCondition_ReturnsTrue_ForValidTrueCondition()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var whileCmd = new MyWhile();

            whileCmd.Set(program, "5 >= 5");

            // Use reflection to access the private EvaluateCondition(string) method
            var method = typeof(MyWhile).GetMethod("EvaluateCondition", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(method, "EvaluateCondition method not found via reflection.");
            var result = (bool)method.Invoke(whileCmd, new object[] { "5 >= 5" });

            Assert.IsTrue(result);
        }

        /// <summary>
        /// Verifies that setting WHILE without a condition throws a <see cref="CommandException"/>.
        /// </summary>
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