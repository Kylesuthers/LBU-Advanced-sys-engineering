using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Simple integer array wrapper with bounds checking.
    /// </summary>
    public class MyArray
    {
        private readonly double[] _data;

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
            : this(size, isReal: false)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MyArray"/> class with the specified size
        /// and storage type.
        /// </summary>
        /// <param name="size">The number of elements in the array. Must be greater than 0.</param>
        /// <param name="isReal">True to allow real (double) values; false to restrict to integers.</param>
        public MyArray(int size, bool isReal)
        {
            if (size <= 0)
                throw new ArgumentException("Array size must be greater than 0.");
            _data = new double[size];
            IsReal = isReal;
        }

        /// <summary>
        /// True when this array stores real (double) values; false for integer-only arrays.
        /// </summary>
        public bool IsReal { get; }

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
            return Convert.ToInt32(_data[index]);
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

        /// <summary>
        /// Gets the value at the specified index as a double (useful for real arrays).
        /// </summary>
        public double GetDouble(int index)
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException("Array index out of range.");
            return _data[index];
        }

        /// <summary>
        /// Sets the value at the specified index using a double. Integer arrays reject fractional values.
        /// </summary>
        public void SetDouble(int index, double value)
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException("Array index out of range.");

            if (!IsReal && value != Math.Truncate(value))
                throw new ArgumentException("Cannot store non-integer value in integer array.");

            _data[index] = value;
        }
    }
}