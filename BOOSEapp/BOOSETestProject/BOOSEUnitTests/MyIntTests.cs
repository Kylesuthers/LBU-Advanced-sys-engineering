using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyInt"/>.
    /// </summary>
    [TestClass]
    public class MyIntTests : TestBase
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
        /// Verifies that the command can be instantiated.
        /// </summary>
        [TestMethod]
        public void Constructor_CreatesInstance_Successfully()
        {
            var obj = new MyInt();

            Assert.IsNotNull(obj);
        }

        /// <summary>
        /// Verifies declaration without assignment initializes the variable to zero.
        /// </summary>
        [TestMethod]
        public void Execute_DeclaresVariableWithDefaultZero_WhenNoAssignmentProvided()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyInt();

            command.Set(program, "counter");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("counter"));
            Assert.AreEqual(0d, MyVariables.Get("counter"));
        }

        /// <summary>
        /// Verifies declaration with assignment stores the initial value.
        /// </summary>
        [TestMethod]
        public void Execute_AssignsInitialValue_WhenAssignmentProvided()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyInt();

            command.Set(program, "count = 12");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("count"));
            Assert.AreEqual(12d, MyVariables.Get("count"));
        }

        /// <summary>
        /// Verifies that non-integer initial values are rejected.
        /// </summary>
        [TestMethod]
        public void Set_ThrowsException_WhenInitialValueIsNotWholeNumber()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyInt();

            Assert.ThrowsException<CommandException>(() =>
            {
                command.Set(program, "count = 12.5");
            });
        }

        /// <summary>
        /// Verifies that redeclaring an existing variable throws <see cref="StoredProgramException"/>.
        /// </summary>
        [TestMethod]
        public void Execute_ThrowsException_WhenVariableAlreadyExists()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);

            var first = new MyInt();
            first.Set(program, "x");
            first.Execute();

            var second = new MyInt();
            second.Set(program, "x");

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                second.Execute();
            });
        }
    }
}