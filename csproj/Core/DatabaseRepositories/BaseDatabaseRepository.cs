using System.Collections.Specialized;

namespace FakeMessenger.Core.DatabaseRepositories;

public abstract class BaseDatabaseRepository<T> : IDatabaseRepository<T>
{
    public event NotifyCollectionChangedEventHandler? CollectionChanged;

    public BaseDatabaseRepository()
    {
        CollectionChanged = null;
        InitDatabase();
    }

    protected abstract void InitDatabase();
    
    public abstract bool TryGetValue(string key, out T value);
    public abstract IEnumerable<string> EnumerateKeys();

    protected abstract void AddToDatabase(T value);
    protected abstract void ClearDatabase();
    protected abstract void DeleteFromDatabase(string key);

    public virtual void Add(T item)
    {
        AddToDatabase(item);

        NotifyCollectionChangedEventArgs eventArgs = new(
            NotifyCollectionChangedAction.Add, 
            item,
            EnumerateKeys().ToList().Count
        );

        CollectionChangedInvoke(eventArgs);
    }

    public virtual void Remove(string key)
    {   
        int index = EnumerateKeys().ToList().IndexOf(key);

        if (!TryGetValue(key, out T value)) return;

        DeleteFromDatabase(key);
        
        NotifyCollectionChangedEventArgs eventArgs = new(
            NotifyCollectionChangedAction.Remove, 
            value,
            index
        );

        CollectionChangedInvoke(eventArgs);
    }

    public virtual void Clear()
    {
        ClearDatabase();

        NotifyCollectionChangedEventArgs eventArgs = new(
            NotifyCollectionChangedAction.Reset
        );

        CollectionChangedInvoke(eventArgs);
    }

    protected void CollectionChangedInvoke(NotifyCollectionChangedEventArgs eventArgs)
    {
        CollectionChanged?.Invoke(this, eventArgs);
    }
}