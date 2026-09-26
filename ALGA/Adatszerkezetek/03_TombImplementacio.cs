using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // 3. heti labor feladat - Tesztek: 03_TombImplementacioTesztek.cs

    public class TombVerem<T> : Verem<T>
    {
        private T[] E;
        private int _n;

        public bool Ures { get; }

        public TombVerem(int meret)
        {
            _n = 0;
            E = new T[meret];
        }

        public void Verembe(T ertek)
        {
            if (_n >= E.Length)
            {
                throw new NincsHelyKivetel();
            }
            E[_n++] = ertek;
        }

        public T Verembol()
        {
            if (_n <= 0)
            {
                throw new NincsElemKivetel();
            }
            return E[--_n];
        }

        public T Felso()
        {
            return E[_n];
        }
    }

    public class TombSor<T> : Sor<T>
    {
        private T[] E;
        private int _e;
        private int _u;
        private int _n;

        public TombSor(int meret)
        {
            E = new T[meret];
            _e = -1;
            _u = -1;
            _n = 0;

        }


        public bool Ures { get; }

        public void Sorba(T ertek)
        {
            if(_n < E.Length)
            {
                _n++;
                _u %= E.Length;
                E[_u] = ertek;
            } else {
                throw new NincsHelyKivetel();
            }
        }

        public T Sorbol()
        {
            if(_n > 0)
            {
                _n--;
                _e %= E.Length;
                return E[_e];
            } else {
                throw new NincsElemKivetel();
            }
        }

        public T Elso()
        {
            if(_n > 0)
            {
                return E[_e % E.Length];
            } else {
                throw new NincsElemKivetel();
            }
        }
    }
}
