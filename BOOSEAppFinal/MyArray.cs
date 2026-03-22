using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Simple integer array wrapper with bounds checking.
    /// </summary>
    public class MyArray
    {
        private readonly int[] _data;

        /// <summary>
        /// Gets the number of elements contained in the array.
        /// </summary>
        public int Length => _data.Length;

        /// <summary>
        /// Initializes a new instance of the <see cref="MyArray"/> class with the specified size.
        /// </summary>
        /// <param name="size">The number of elements in the array. Must be greater than 0.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="size"/> is less than or equal to 0.</exception>
        public MyArray(int size)
        {
            if (size <= 0)
                throw new ArgumentException("Array size must be greater than 0.");
            _data = new int[size];
        }


        /// <summary>
        /// Gets the value at the specified index in the array.
        /// </summary>
        /// <param name="index">The zero-based index of the element to retrieve.</param>
        /// <returns>The value at the specified index.</returns>
        /// <exception cref="IndexOutOfRangeException">Thrown when <paramref name="index"/> is outside the bounds of the array.</exception>
        public int Get(int index)
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException("Array index out of range.");
            return _data[index];
        }

        /// <summary>
        /// Sets the value at the specified index in the array.
        /// </summary>
        /// <param name="index">The zero-based index at which to set the value.</param>
        /// <param name="value">The value to set at the specified index.</param>
        /// <exception cref="IndexOutOfRangeException">Thrown when <paramref name="index"/> is outside the bounds of the array.</exception>
        public void Set(int index, int value)
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException("Array index out of range.");
            _data[index] = value;
        }
    }
}