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
