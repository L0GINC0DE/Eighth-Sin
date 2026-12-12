using System;
using System.Collections.Generic;

/// <summary>
/// 셔플백. 넣어둔 묶음을 전부 꺼내야 다시 채운다.
/// 그래서 묶음 단위로 보면 비율이 정확히 지켜진다.
/// </summary>
public class ShuffleBag<T>
{
    private readonly List<T> source = new();
    private readonly List<T> pool = new();
    private readonly Random rng;

    public bool IsEmpty => source.Count == 0;

    public ShuffleBag(Random rng)
    {
        this.rng = rng ?? new Random();
    }

    public void Add(T item, int count)
    {
        for (int i = 0; i < count; i++)
            source.Add(item);
    }

    public T Draw()
    {
        if (IsEmpty) throw new InvalidOperationException("셔플백이 비어 있음");
        if (pool.Count == 0) pool.AddRange(source);

        int index = rng.Next(pool.Count);
        int last = pool.Count - 1;
        T item = pool[index];
        pool[index] = pool[last];
        pool.RemoveAt(last);
        return item;
    }
}
