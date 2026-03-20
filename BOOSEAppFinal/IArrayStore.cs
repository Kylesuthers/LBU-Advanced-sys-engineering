namespace BOOSEAppFinal
{
    /// <summary>
    /// Simple store for named integer arrays.
    /// </summary>
    public interface IArrayStore
    {
        /// <summary>
        /// Determines whether an array with the specified name exists in the store.
        /// </summary>
        /// <param name="name">The name of the array to check for existence.</param>
        /// <returns><c>true</c> if the array exists; otherwise, <c>false</c>.</returns>
        bool Exists(string name);

        /// <summary>
        /// Creates a new integer array with the specified name and size.
        /// </summary>
        /// <param name="name">The name to assign to the new array.</param>
        /// <param name="size">The size of the array to create.</param>
        void Create(string name, int size);
        /// <summary>
        /// Retrieves the integer array associated with the specified name.
        /// </summary>
        /// <param name="name">The name of the array to retrieve.</param>
        /// <returns>The <see cref="MyArray"/> instance associated with the specified name.</returns>
        MyArray Get(string name);
        /// <summary>
        /// Removes all arrays from the store.
        /// </summary>
        void Clear();
    }
}