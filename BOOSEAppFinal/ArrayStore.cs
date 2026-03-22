using System;
using System.Collections.Generic;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Stores named arrays for the current program run.
    /// Singleton so commands all use the same store.
    /// </summary>
    public sealed class ArrayStore
    {
        /// <summary>
        /// Gets the singleton instance of the <see cref="ArrayStore"/>.
        /// </summary>
        public static ArrayStore Instance { get; } = new ArrayStore();

        private readonly Dictionary<string, MyArray> arrays =
            new Dictionary<string, MyArray>(StringComparer.OrdinalIgnoreCase);

        private ArrayStore() { }

        /// <summary>
        /// Creates a new integer array with the specified name and size.
        /// </summary>
        /// <param name="name">The name of the array to create.</param>
        /// <param name="size">The size of the array to create.</param>
        public void Create(string name, int size) => Create(name, size, "int");

        /// <summary>
        /// Creates a new array with the specified name, size, and type.
        /// </summary>
        /// <param name="name">The name of the array to create.</param>
        /// <param name="size">The size of the array to create.</param>
        /// <param name="typeToken">The type of the array ("int" or "real").</param>
        public void Create(string name, int size, string typeToken)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Array name cannot be empty.");
            if (size <= 0) throw new ArgumentException("Array size must be greater than 0.");
            if (arrays.ContainsKey(name)) throw new ArgumentException($"Array '{name}' already exists.");

            bool isReal = (typeToken ?? "int").Trim().Equals("real", StringComparison.OrdinalIgnoreCase);
            arrays[name] = new MyArray(size, isReal);
        }

        /// <summary>
        /// Retrieves the array with the specified name.
        /// Throws <see cref="KeyNotFoundException"/> if the array does not exist.
        /// </summary>
        /// <param name="name">The name of the array to retrieve.</param>
        /// <returns>The <see cref="MyArray"/> instance associated with the specified name.</returns>
        public MyArray Get(string name)
        {
            if (!arrays.TryGetValue(name, out var arr))
                throw new KeyNotFoundException($"Array '{name}' does not exist.");
            return arr;
        }

        /// <summary>
        /// Removes all arrays from the store.
        /// </summary>
        public void Clear() => arrays.Clear();
    }
}