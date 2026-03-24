using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="ArrayStore"/>.
    /// </summary>
    [TestClass]
    public class ArrayStoreTests : TestBase
    {
        /// <summary>
        /// Verifies that the store can create and return an integer array.
        /// </summary>
        [TestMethod]
        public void CreateAndGet_IntegerArray_Works()
        {
            ArrayStore.Instance.Create("numbers", 4);

            var array = ArrayStore.Instance.Get("numbers");

            Assert.AreEqual(4, array.Length);
            Assert.IsFalse(array.IsReal);
        }
    }
}
