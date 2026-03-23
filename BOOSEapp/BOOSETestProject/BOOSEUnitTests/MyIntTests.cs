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
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        [TestMethod]
        public void Constructor_CreatesInstance_Successfully()
        {
            var obj = new MyInt();

            Assert.IsNotNull(obj);
        }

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