using System;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyReal"/>.
    /// </summary>
    [TestClass]
    public class MyRealTests : TestBase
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
            var obj = new MyReal();

            Assert.IsNotNull(obj);
        }

        /// <summary>
        /// Verifies that declaring a real variable without assignment stores 0.0.
        /// </summary>
        [TestMethod]
        public void Execute_DeclaresVariableWithDefaultZero_WhenNoAssignmentProvided()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyReal();

            command.Set(program, "score");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("score"));
            Assert.AreEqual(0d, MyVariables.Get("score"));
        }

        /// <summary>
        /// Verifies that a real assignment stores the evaluated value.
        /// </summary>
        [TestMethod]
        public void Execute_AssignsEvaluatedValue_WhenAssignmentProvided()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyReal();

            command.Set(program, "rate = 12.5");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("rate"));
            Assert.AreEqual(12.5d, MyVariables.Get("rate"));
        }

        /// <summary>
        /// Verifies that assignment expressions can use existing variables.
        /// </summary>
        [TestMethod]
        public void Execute_AssignsExpressionValue_WhenVariablesExist()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyReal();

            MyVariables.Set("x", 2.5);

            command.Set(program, "y = x + 1.25");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("y"));
            Assert.AreEqual(3.75d, MyVariables.Get("y"));
        }

        /// <summary>
        /// Verifies that whitespace around variable names and expressions is handled.
        /// </summary>
        [TestMethod]
        public void Execute_TrimsInputAroundEquals_WhenWhitespaceIsPresent()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyReal();

            command.Set(program, "   total   =   9.99   ");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("total"));
            Assert.AreEqual(9.99d, MyVariables.Get("total"));
        }

        /// <summary>
        /// Verifies that invalid expressions throw during execution.
        /// </summary>
        [TestMethod]
        public void Execute_ThrowsException_WhenExpressionIsInvalid()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyReal();

            command.Set(program, "z = 5 +");

            Assert.ThrowsException<Exception>(() =>
            {
                command.Execute();
            });
        }
    }
}