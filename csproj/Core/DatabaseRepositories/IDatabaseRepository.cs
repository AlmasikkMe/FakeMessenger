using System.Collections.Specialized;

namespace FakeMessenger.Core.DatabaseRepositories;

public interface IDatabaseRepository<T>
{
    event NotifyCollectionChangedEventHandler CollectionChanged;
    
    bool TryGetValue(string key, out T value);
    IEnumerable<string> EnumerateKeys();

    void Add(T element);
    void Remove(string key);
    void Clear();
}