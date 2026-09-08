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

public class FeladatTarolo<T> where T : IVegrehajthato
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
