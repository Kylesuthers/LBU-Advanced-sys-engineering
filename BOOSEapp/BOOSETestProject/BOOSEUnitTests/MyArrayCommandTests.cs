using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyArrayCommand"/>.
    /// </summary>
    [TestClass]
    public class MyArrayCommandTests : TestBase
    {
        /// <summary>
        /// Verifies that the command creates an integer array with the requested size.
        /// </summary>
        [TestMethod]
        public void Execute_CreatesIntegerArray()
        {
            var program = new MyStoredProgram(new AppCanvas(640, 480));
            var cmd = new MyArrayCommand();

            cmd.Set(program, "numbers 4");
            cmd.Execute();

            var array = ArrayStore.Instance.Get("numbers");

            Assert.AreEqual(4, array.Length);
            Assert.IsFalse(array.IsReal);
        }
    }
}
