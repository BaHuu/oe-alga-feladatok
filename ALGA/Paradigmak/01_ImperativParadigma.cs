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

    public IEnumerator<T> GetEnumerator()
    {
        return new FeladatTaroloBejaro<T>(tarolo, n);
    }

    private IEnumerator GetEnumerator1()
    {
        return this.GetEnumerator();
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator1();
    }
}

public class FeladatTaroloBejaro<T> : IEnumerator<T>
{
    private T[] _tarolo;
    int n;
    int aktualisIndex = 0;

    private T _current;

    public T Current
    {
        get
        {
            return _current;
        }
    }

    private object Current1
    {

        get { return this.Current; }
    }

    object IEnumerator.Current
    {
        get { return Current1; }
    }

    public void Reset()
    {
        aktualisIndex = 0;
    }

    public bool MoveNext()
    {
        if (aktualisIndex < n)
        {
            _current = _tarolo[aktualisIndex];
            aktualisIndex++;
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
        this.n = n;
    }

    private bool disposedValue = false;
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposedValue)
        {
            if (disposing)
            {
                // Dispose of managed resources.
            }
            //_current = null;

        }

        this.disposedValue = true;
    }

     ~FeladatTaroloBejaro()
    {
        Dispose(disposing: false);
    }
}

public class TaroloMegteltKivetel : Exception
{
    public TaroloMegteltKivetel(string message) : base(message)
    {
    }
}

public class FuggoFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato, IFuggo
{
    public FuggoFeladatTarolo(int meret) : base(meret)
    { }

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
