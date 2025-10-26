
using System;
using System.Collections.Generic;

public class ObservableDictionary<TKey, TValue> : Dictionary<TKey, TValue>
{
    public event Action DictionaryChanged;

    public new void Add(TKey key, TValue value)
    {
        base.Add(key, value);
        DictionaryChanged?.Invoke();
    }

    public new bool Remove(TKey key)
    {
        var result = base.Remove(key);
        if (result) DictionaryChanged?.Invoke();
        return result;
    }

    public new TValue this[TKey key]
    {
        get => base[key];
        set
        {
            base[key] = value;
            DictionaryChanged?.Invoke();
        }
    }
}