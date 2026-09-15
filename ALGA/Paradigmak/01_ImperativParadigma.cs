using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak;


public interface IVegrehajthato
{
    void Vegrehajtas();
}

public interface IFuggo
{
    bool FuggosegTeljesul { get; }
}

public class FeladatTarolo<T> : IEnumerable<T> where T : IVegrehajthato
{
    internal T[] tarolo;
    internal int n = 0;

    public void Felvesz(T elem)
    {
        if (n < tarolo.Length)
        {
            tarolo[n++] = elem;
        }
        else
        {
            throw new TaroloMegteltKivetel("A tároló megtelt, nem lehet több elemet felvenni.");
        }
    }

    public FeladatTarolo(int meret)
    {
        tarolo = new T[meret];
    }

    public virtual void MindentVegrehajt()
    {
        for (int i = 0; i < n; i++)
        {
            tarolo[i].Vegrehajtas();
        }
    }

    public virtual IEnumerator<T> GetEnumerator()
    {
        return new FeladatTaroloBejaro<T>(tarolo, n);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

public class FeladatTaroloBejaro<T> : IEnumerator<T>
{
    private readonly T[] _tarolo;
    private readonly int _n;
    private int _aktualisIndex = 0;

    private T? _current;

    public T Current => _current!;


    object? IEnumerator.Current => Current;

    public void Reset()
    {
        _aktualisIndex = 0;
        _current = default;
    }

    public bool MoveNext()
    {
        if (_aktualisIndex < _n)
        {
            _current = _tarolo[_aktualisIndex];
            _aktualisIndex++;
            return true;
        }
        else
        {
            return false;
        }
    }

    public FeladatTaroloBejaro(T[] tarolo, int n)
    {
        _tarolo = tarolo;
        this._n = n;
    }


    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}

public class TaroloMegteltKivetel : Exception
{
    public TaroloMegteltKivetel(string message) : base(message) {}
}

public class FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo
{
    public FuggoFeladatTarolo(int meret) : base(meret) {}

    public override void MindentVegrehajt()
    {
        for (int i = 0; i < n; i++)
        {
            if (tarolo[i].FuggosegTeljesul)
            {
                tarolo[i].Vegrehajtas();
            }
        }
    }
}
