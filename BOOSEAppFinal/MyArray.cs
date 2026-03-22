using System;
using BOOSE;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Single array type that supports integer or real storage.
    /// Internally stores values as doubles; integer arrays reject fractional writes.
    /// </summary>
    public class MyArray
    {
                    private readonly double[] _data;
        /// <summary>
        /// Gets the number of elements contained in the array.
        /// </summary>
        public int Length => _data.Length;
        /// <summary>
        /// Gets a value indicating whether this array stores real (double) values.
        /// If <c>true</c>, the array stores real values; otherwise, it stores integer values only.
        /// </summary>
        public bool IsReal { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MyArray"/> class with the specified size and type.
        /// </summary>
        /// <param name="size">The number of elements in the array. Must be greater than 0.</param>
        /// <param name="isReal">If <c>true</c>, the array stores real (double) values; otherwise, it stores integer values only.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="size"/> is less than or equal to 0.</exception>
        public MyArray(int size, bool isReal = false)
        {
            if (size <= 0) throw new ArgumentException("Array size must be greater than 0.", nameof(size));
            _data = new double[size];
            IsReal = isReal;
        }

        /// <summary>
        /// Gets the value at the specified index as a double.
        /// </summary>
        /// <param name="index">The zero-based index of the value to retrieve.</param>
        /// <returns>The double value at the specified index.</returns>
        /// <exception cref="IndexOutOfRangeException">Thrown when the index is out of range.</exception>
        public double GetDouble(int index)
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException("Array index out of range.");
            return _data[index];
        }

        /// <summary>
        /// Sets the value at the specified index as a double.
        /// For integer arrays, only integer values are allowed; fractional values will throw a CommandException.
        /// </summary>
        /// <param name="index">The zero-based index at which to set the value.</param>
        /// <param name="value">The double value to set.</param>
        /// <exception cref="IndexOutOfRangeException">Thrown when the index is out of range.</exception>
        /// <exception cref="CommandException">Thrown when attempting to store a non-integer value in an integer array.</exception>
        public void SetDouble(int index, double value)
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException("Array index out of range.");

            if (!IsReal && value != Math.Truncate(value))
                throw new CommandException("Cannot store non-integer value in integer array.");

            _data[index] = value;
        }

        // Convenience helpers used by existing code
        /// <summary>
        /// Gets the value at the specified index as an integer.
        /// </summary>
        /// <param name="index">The zero-based index of the value to retrieve.</param>
        /// <returns>The integer value at the specified index.</returns>
        public int GetInt(int index) => Convert.ToInt32(GetDouble(index));
        /// <summary>
        /// Sets the value at the specified index as an integer.
        /// For integer arrays, only integer values are allowed.
        /// </summary>
        /// <param name="index">The zero-based index at which to set the value.</param>
        /// <param name="value">The integer value to set.</param>
        public void SetInt(int index, int value) => SetDouble(index, value);
    }
}