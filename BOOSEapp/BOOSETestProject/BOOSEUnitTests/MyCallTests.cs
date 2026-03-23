using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyCall"/>.
    /// </summary>
    [TestClass]
    public class MyCallTests : TestBase
    {
        /// <summary>
        /// Ensures the constructor creates a valid instance.
        /// </summary>
        [TestMethod]
        public void Constructor_CreatesInstance_Successfully()
        {
            var obj = new MyCall();

            Assert.IsNotNull(obj);
        }

        /// <summary>
        /// Ensures <see cref="MyCall.Execute"/> does not throw when a program and method text are set.
        /// </summary>
        [TestMethod]
        public void Execute_DoesNotThrow_WhenCommandIsSet()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var call = new MyCall();

            call.Set(program, "myMethod");
            call.Execute();
        }

        /// <summary>
        /// Ensures <see cref="MyCall.CheckParameters"/> does not throw for an empty parameter list.
        /// </summary>
        [TestMethod]
        public void CheckParameters_DoesNotThrow_WhenCalledWithEmptyArray()
        {
            var call = new MyCall();

            call.CheckParameters([]);
        }

        /// <summary>
        /// Ensures <see cref="MyCall.Set"/> accepts empty text.
        /// </summary>
        [TestMethod]
        public void Set_DoesNotThrow_WhenMethodNameIsEmpty()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var call = new MyCall();

            call.Set(program, "");
        }

        /// <summary>
        /// Ensures <see cref="MyCall.Set"/> accepts null text.
        /// </summary>
        [TestMethod]
        public void Set_DoesNotThrow_WhenMethodNameIsNull()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var call = new MyCall();

            call.Set(program, null);
        }

        /// <summary>
        /// Ensures <see cref="MyCall.Execute"/> does not throw even before <see cref="MyCall.Set"/>.
        /// </summary>
        [TestMethod]
        public void Execute_DoesNotThrow_WhenCalledBeforeSet()
        {
            var call = new MyCall();

            call.Execute();
        }

        /// <summary>
        /// Ensures calling a non-existent method does not throw in current minimal implementation.
        /// </summary>
        [TestMethod]
        public void Execute_DoesNotThrow_WhenMethodDoesNotExist()
        {
            var canvas = new AppCanvas(640, 480);
            var program = new MyStoredProgram(canvas);
            var call = new MyCall();

            call.Set(program, "missingMethod");
            call.Execute();
        }
    }
}
