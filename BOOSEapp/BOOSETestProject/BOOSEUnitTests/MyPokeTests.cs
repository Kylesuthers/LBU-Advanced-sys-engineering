using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyPoke"/>.
    /// </summary>
    [TestClass]
    public class MyPokeTests : TestBase
    {
        /// <summary>
        /// Clears shared array and variable state before each test.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            ArrayStore.Instance.Clear();
            MyVariables.Clear(); // if available
        }

        /// <summary>
        /// Clears shared array and variable state after each test.
        /// </summary>
        [TestCleanup]
        public void TestCleanup()
        {
            ArrayStore.Instance.Clear();
            MyVariables.Clear(); // if available
        }

        /// <summary>
        /// Verifies that a valid poke command writes the expected value into an array index.
        /// </summary>
        [TestMethod]
        public void Execute_WritesValueIntoArray_WhenInputIsValid()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyPoke();

            ArrayStore.Instance.Create("nums", 5);
            command.Set(program, "nums 2 = 99");
            command.Execute();

            Assert.AreEqual(99, ArrayStore.Instance.Get("nums").GetInt(2));
        }

        /// <summary>
        /// Verifies that invalid poke syntax throws a <see cref="CommandException"/>.
        /// </summary>
        [TestMethod]
        public void Set_ThrowsException_WhenSyntaxIsInvalid()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyPoke();

            Assert.ThrowsException<CommandException>(() =>
            {
                command.Set(program, "nums 2 99");
            });
        }

        /// <summary>
        /// Verifies that execution fails when the index token references a missing variable.
        /// </summary>
        [TestMethod]
        public void Execute_ThrowsException_WhenVariableTokenDoesNotExist()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyPoke();

            ArrayStore.Instance.Create("nums", 5);
            command.Set(program, "nums missingVar = 5");

            Assert.ThrowsException<StoredProgramException>(() =>
            {
                command.Execute();
            });
        }
    }
}