using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Represents an array variable in the custom BOOSE interpreter.
    /// 
    /// This replaces the BOOSE <c>Array</c> type but without the restrictions
    /// present in the BOOSE DLL (e.g., fixed indexing, strict bounds, etc.).
    /// 
    /// Internally, a <see cref="MyArray"/> stores its elements as a <see cref="double"/>[]
    /// so it can hold integer-like or real-like values consistently.
    /// </summary>
    public class MyArray : MyVariable
    {
        /// <summary>
        /// The internal numeric array. Elements default to 0.
        /// </summary>
        public double[] Elements { get; private set; }

        /// <summary>
        /// The number of elements in the array.
        /// Provided for convenience.
        /// </summary>
        public int Length => Elements.Length;

        /// <summary>
        /// Creates a new array variable with the given name and size.
        /// </summary>
        /// <param name="name">The identifier as used in BOOSE source code.</param>
        /// <param name="size">The number of elements in the array.</param>
        /// <exception cref="ArgumentException">
        /// Thrown if size is less than 1.
        /// </exception>
        public MyArray(string name, int size)
            : base(name)
        {
            if (size < 1)
                throw new ArgumentException("Array size must be at least 1.");

            Elements = new double[size];
        }

        /// <summary>
        /// Retrieves a value from the array at a given index.
        /// (Your PEEK command will call this.)
        /// </summary>
        public double Get(int index)
        {
            if (index < 0 || index >= Elements.Length)
                throw new IndexOutOfRangeException($"Index {index} is outside array '{Name}'.");

            return Elements[index];
        }

        /// <summary>
        /// Writes a value to the array at a given index.
        /// (Your POKE command will call this.)
        /// </summary>
        public void Set(int index, double value)
        {
            if (index < 0 || index >= Elements.Length)
                throw new IndexOutOfRangeException($"Index {index} is outside array '{Name}'.");

            Elements[index] = value;
        }

        /// <summary>
        /// Returns a readable summary, e.g.:
        /// nums = [1, 2, 3, 0, 0]
        /// </summary>
        public override string ToString()
        {
            return $"{Name} = [{string.Join(", ", Elements)}]";
        }
    }
}
