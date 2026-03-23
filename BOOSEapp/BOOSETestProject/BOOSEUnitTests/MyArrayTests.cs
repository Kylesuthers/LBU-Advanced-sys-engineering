using BOOSE;
using BOOSEAppFinal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BOOSEUnitTests
{
    /// <summary>
    /// Unit tests for <see cref="MyArray"/>.
    /// </summary>
    [TestClass]
    public class MyArrayTests : TestBase
    {
        /// <summary>
        /// Ensures the constructor creates an integer array with the expected length.
        /// </summary>
        [TestMethod]
        public void Constructor_CreatesIntegerArray_WithExpectedLength()
        {
            var array = new MyArray(5);

            Assert.AreEqual(5, array.Length);
            Assert.IsFalse(array.IsReal);
        }

        /// <summary>
        /// Ensures the constructor correctly creates a real-valued array when requested.
        /// </summary>
        [TestMethod]
        public void Constructor_CreatesRealArray_WhenFlagIsTrue()
        {
            var array = new MyArray(10, true);

            Assert.AreEqual(10, array.Length);
            Assert.IsTrue(array.IsReal);
        }

        /// <summary>
        /// Verifies that a real array can store fractional values.
        /// </summary>
        [TestMethod]
        public void SetDouble_StoresFraction_WhenArrayIsReal()
        {
            var array = new MyArray(5, true);

            array.SetDouble(2, 3.75);

            Assert.AreEqual(3.75d, array.GetDouble(2));
        }

        /// <summary>
        /// Verifies that a real array can store integer values.
        /// </summary>
        [TestMethod]
        public void SetDouble_StoresInteger_WhenArrayIsReal()
        {
            var array = new MyArray(5, true);

            array.SetDouble(1, 10);

            Assert.AreEqual(10d, array.GetDouble(1));
        }

        /// <summary>
        /// Ensures that integer arrays reject fractional values by throwing a <see cref="CommandException"/>.
        /// </summary>
        [TestMethod]
        public void SetDouble_ThrowsException_WhenIntegerArrayGetsFraction()
        {
            var array = new MyArray(5, false);

            Assert.ThrowsException<CommandException>(() =>
            {
                array.SetDouble(1, 2.5);
            });
        }

        /// <summary>
        /// Ensures that integer arrays correctly store integer values.
        /// </summary>
        [TestMethod]
        public void SetDouble_StoresInteger_WhenArrayIsInteger()
        {
            var array = new MyArray(5, false);

            array.SetDouble(3, 7);

            Assert.AreEqual(7d, array.GetDouble(3));
        }

        /// <summary>
        /// Ensures that uninitialised array elements return zero.
        /// </summary>
        [TestMethod]
        public void GetDouble_ReturnsZero_ForUninitialisedIndex()
        {
            var array = new MyArray(5);

            Assert.AreEqual(0d, array.GetDouble(3));
        }

        /// <summary>
        /// Ensures that setting a value outside the array bounds throws an <see cref="IndexOutOfRangeException"/>.
        /// </summary>
        [TestMethod]
        public void SetDouble_ThrowsException_WhenIndexOutOfRange()
        {
            var array = new MyArray(5);

            Assert.ThrowsException<IndexOutOfRangeException>(() =>
            {
                array.SetDouble(10, 3);
            });
        }

        /// <summary>
        /// Ensures that retrieving a value outside the array bounds throws an <see cref="IndexOutOfRangeException"/>.
        /// </summary>
        [TestMethod]
        public void GetDouble_ThrowsException_WhenIndexOutOfRange()
        {
            var array = new MyArray(5);

            Assert.ThrowsException<IndexOutOfRangeException>(() =>
            {
                array.GetDouble(-1);
            });
        }

        /// <summary>
        /// Ensures that negative indices are rejected when setting values.
        /// </summary>
        [TestMethod]
        public void SetDouble_ThrowsException_WhenIndexIsNegative()
        {
            var array = new MyArray(5);

            Assert.ThrowsException<IndexOutOfRangeException>(() =>
            {
                array.SetDouble(-2, 5);
            });
        }
    }
}
