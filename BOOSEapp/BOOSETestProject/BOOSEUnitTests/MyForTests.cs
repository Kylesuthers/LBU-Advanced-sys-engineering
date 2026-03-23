using System;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyFor"/>.
    /// </summary>
    [TestClass]
    public class MyForTests : TestBase
    {
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        [TestMethod]
        public void Execute_UpdatesLoopVariableAcrossRange_WhenParametersAreValid()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var cmd = new MyFor();

            cmd.Set(program, "i = 1 to 3");
            cmd.Execute();

            Assert.IsTrue(MyVariables.Exists("i"));
            Assert.AreEqual(3d, MyVariables.Get("i"));
        }

        [TestMethod]
        public void Execute_RespectsStepValue_WhenStepProvided()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var cmd = new MyFor();

            cmd.Set(program, "i = 1 to 5 step 2");
            cmd.Execute();

            Assert.IsTrue(MyVariables.Exists("i"));
            Assert.AreEqual(5d, MyVariables.Get("i"));
        }

        [TestMethod]
        public void Execute_ThrowsException_WhenStepIsZero()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var cmd = new MyFor();

            cmd.Set(program, "i = 1 to 3 step 0");

            Assert.ThrowsException<Exception>(() =>
            {
                cmd.Execute();
            });
        }
    }
}