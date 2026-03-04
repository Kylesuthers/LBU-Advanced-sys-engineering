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
        public static ArrayStore Instance { get; } = new ArrayStore();

        private readonly Dictionary<string, MyArray> arrays =
            new Dictionary<string, MyArray>(StringComparer.OrdinalIgnoreCase);

        private ArrayStore() { }

        public void Create(string name, int size)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Array name cannot be empty.");
            if (size <= 0) throw new ArgumentException("Array size must be greater than 0.");
            if (arrays.ContainsKey(name)) throw new ArgumentException($"Array '{name}' already exists.");

            arrays[name] = new MyArray(size);
        }

        public MyArray Get(string name)
        {
            if (!arrays.TryGetValue(name, out var arr))
                throw new KeyNotFoundException($"Array '{name}' does not exist.");
            return arr;
        }

        public void Clear() => arrays.Clear();
    }
}