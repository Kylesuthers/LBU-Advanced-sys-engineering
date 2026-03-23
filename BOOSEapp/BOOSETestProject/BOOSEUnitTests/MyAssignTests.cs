using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyAssign"/>.
    /// </summary>
    [TestClass]
    public class MyAssignTests : TestBase
    {
        /// <summary>
        /// Clears shared variable state before each test.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        /// <summary>
        /// Verifies that the command can be constructed.
        /// </summary>
        [TestMethod]
        public void Constructor_CreatesInstance_Successfully()
        {
            var obj = new MyAssign();

            Assert.IsNotNull(obj);
        }

        /// <summary>
        /// Verifies that executing assignment with a numeric literal stores the value.
        /// </summary>
        [TestMethod]
        public void Execute_AssignsLiteralValue_WhenInputIsValid()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyAssign();

            command.Set(program, "x = 10");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("x"));
            Assert.AreEqual(10d, MyVariables.Get("x"));
        }

        /// <summary>
        /// Verifies that assignment expressions can reference existing variables.
        /// </summary>
        [TestMethod]
        public void Execute_AssignsExpressionValue_WhenVariablesExist()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyAssign();

            MyVariables.Set("x", 7);

            command.Set(program, "y = x + 3");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("y"));
            Assert.AreEqual(10d, MyVariables.Get("y"));
        }

        /// <summary>
        /// Verifies that invalid assignment format throws.
        /// </summary>
        [TestMethod]
        public void Set_ThrowsException_WhenEqualsIsMissing()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyAssign();

            Assert.ThrowsException<CommandException>(() =>
            {
                command.Set(program, "x 10");
            });
        }

        /// <summary>
        /// Verifies that invalid assignment format with multiple '=' throws.
        /// </summary>
        [TestMethod]
        public void Set_ThrowsException_WhenMultipleEqualsArePresent()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyAssign();

            Assert.ThrowsException<CommandException>(() =>
            {
                command.Set(program, "x = y = 10");
            });
        }

        /// <summary>
        /// Verifies whitespace tolerance around variable and expression.
        /// </summary>
        [TestMethod]
        public void Execute_TrimsInputAroundEquals_WhenWhitespaceIsPresent()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyAssign();

            command.Set(program, "   score   =   42   ");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("score"));
            Assert.AreEqual(42d, MyVariables.Get("score"));
        }
    }
}