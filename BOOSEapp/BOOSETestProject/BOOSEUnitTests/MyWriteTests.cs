using System;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyWrite"/>.
    /// </summary>
    [TestClass]
    public class MyWriteTests : TestBase
    {
        [TestInitialize]
        public void Setup()
        {
            MyVariables.Clear();
        }

        [TestMethod]
        public void Execute_DoesNotThrow_WhenWritingVariableValue()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var cmd = new MyWrite();

            MyVariables.Set("x", 12.5);

            try
            {
                cmd.Set(program, "x");
                cmd.Execute();
            }
            catch (Exception ex)
            {
                Assert.Fail($"Expected no exception, but got: {ex.Message}");
            }
        }

        [TestMethod]
        public void Execute_DoesNotThrow_WhenWritingExpressionValue()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var cmd = new MyWrite();

            try
            {
                cmd.Set(program, "5 + 3");
                cmd.Execute();
            }
            catch (Exception ex)
            {
                Assert.Fail($"Expected no exception, but got: {ex.Message}");
            }
        }

        [TestMethod]
        public void Execute_ThrowsException_WhenExpressionIsInvalid()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var cmd = new MyWrite();

            cmd.Set(program, "5 +");

            Assert.ThrowsException<Exception>(() =>
            {
                cmd.Execute();
            });
        }
    }
}