namespace BOOSEAppFinal
{
    /// <summary>
    /// Simple store for named integer arrays.
    /// </summary>
    public interface IArrayStore
    {
        bool Exists(string name);
        void Create(string name, int size);
        MyArray Get(string name);
        void Clear();
    }
}