using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak;
// 2. heti labor feladat - Tesztek: 02_FunkcionálisParadigmaTesztek.cs

public class FeltetelesTaroloVegrehajtas<T> : FeladatTarolo<T> where T : IVegrehajthato
{
    public FeltetelesTaroloVegrehajtas(int meret) : base(meret) { }

    public void FeltetelesVegrehajtas(Func<T, bool> feltetel)
    {
        for (int i = 0; i < n; i++)
        {
            if(feltetel(tarolo[i]))
            {
                tarolo[i].Vegrehajtas();
            }
        }
    }
}

public class FeltetelesFeladatTaroloBejaro<T> : IEnumerator<T>
{
    private readonly Func<T, bool> _feltetel;
    private readonly T[] _tarolo;
    private readonly int _n;
    private int _aktualisIndex = 0;

    private T? _current;

    public T Current => _current!;

    object? IEnumerator.Current => Current;

    public FeltetelesFeladatTaroloBejaro(T[] tarolo, int n, Func<T, bool> feltetel)
    {
        _feltetel = feltetel;
        _tarolo = tarolo;
        _n = n;
    }

    public void Reset()
    {
        _aktualisIndex = 0;
        _current = default;
    }

    public bool MoveNext()
    {
        while (_aktualisIndex < _n)
        {
            T elem = _tarolo[_aktualisIndex++];

            if (_feltetel(elem))
            {
                _current = elem;
                return true;
            }
        }

        _current = default;
        return false;
    }

    public void Dispose() {}
}
