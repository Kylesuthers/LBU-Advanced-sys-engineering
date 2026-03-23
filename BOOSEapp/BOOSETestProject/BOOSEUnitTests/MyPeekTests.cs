using System.Collections.Generic;
using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyPeek"/>.
    /// </summary>
    [TestClass]
    public class MyPeekTests : TestBase
    {
        /// <summary>
        /// Clears shared array and variable state before each test.
        /// </summary>
        [TestInitialize]
        public void Setup()
        {
            ArrayStore.Instance.Clear();
            MyVariables.Clear();
        }

        /// <summary>
        /// Verifies that peek reads an array value into a global variable when the target is not predeclared.
        /// </summary>
        [TestMethod]
        public void Execute_ReadsValueFromArray_IntoGlobalVariables_WhenTargetIsUndeclared()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyPeek();

            ArrayStore.Instance.Create("nums", 5);
            ArrayStore.Instance.Get("nums").SetInt(3, 42);

            command.Set(program, "x = nums 3");
            command.Execute();

            Assert.IsTrue(MyVariables.Exists("x"));
            Assert.AreEqual(42d, MyVariables.Get("x"));
        }

        /// <summary>
        /// Verifies that invalid peek syntax throws a <see cref="CommandException"/>.
        /// </summary>
        [TestMethod]
        public void Set_ThrowsException_WhenSyntaxIsInvalid()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyPeek();

            Assert.ThrowsException<CommandException>(() =>
            {
                command.Set(program, "x nums 3");
            });
        }

        /// <summary>
        /// Verifies that execution throws when the referenced array does not exist.
        /// </summary>
        [TestMethod]
        public void Execute_ThrowsException_WhenArrayDoesNotExist()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var command = new MyPeek();

            command.Set(program, "x = missing 0");

            Assert.ThrowsException<KeyNotFoundException>(() =>
            {
                command.Execute();
            });
        }
    }
}