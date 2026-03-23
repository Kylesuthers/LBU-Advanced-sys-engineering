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
        [TestInitialize]
        public void TestInitialize()
        {
            ArrayStore.Instance.Clear();
            MyVariables.Clear(); // if available
        }

        [TestCleanup]
        public void TestCleanup()
        {
            ArrayStore.Instance.Clear();
            MyVariables.Clear(); // if available
        }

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