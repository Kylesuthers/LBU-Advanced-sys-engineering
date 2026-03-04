using System;

namespace BOOSEAppFinal
{
    /// <summary>
    /// Simple integer array wrapper with bounds checking.
    /// </summary>
    public class MyArray
    {
        private readonly int[] _data;

        public int Length => _data.Length;

        public MyArray(int size)
        {
            if (size <= 0)
                throw new ArgumentException("Array size must be greater than 0.");
            _data = new int[size];
        }

        public int Get(int index)
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException("Array index out of range.");
            return _data[index];
        }

        public void Set(int index, int value)
        {
            if (index < 0 || index >= _data.Length)
                throw new IndexOutOfRangeException("Array index out of range.");
            _data[index] = value;
        }
    }
}