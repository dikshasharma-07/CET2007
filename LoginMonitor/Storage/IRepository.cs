using System.Collections.Generic;

namespace LoginMonitor.Storage
{
    // Interface: says what a data store must be able to do, not how.
    // T is a generic type, so the same interface works for any kind of record.
    public interface IRepository<T>
    {
        List<T> LoadAll();
        void SaveAll(List<T> items);
    }
}
