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

        public bool Ures { get { return _n == 0; } }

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
            return E[_n-1];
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
            _e = 0;
            _u = 0;
            _n = 0;

        }

        public bool Ures { get{ return _n == 0; } }

        public void Sorba(T ertek)
        {
            if (_n < E.Length)
            {
                E[_u] = ertek;
                _u = (_u + 1) % E.Length;
                _n++;
            }
            else
            {
                throw new NincsHelyKivetel();
            }
        }

        public T Sorbol()
        {
            if (_n > 0)
            {
                T ertek = E[_e];
                _e = (_e + 1) % E.Length;
                _n--;
                return ertek;
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }

        public T Elso()
        {
            if (_n > 0)
            {
                return E[_e % E.Length];
            }
            else
            {
                throw new NincsElemKivetel();
            }
        }
    }

    public class TombLista<T> : IEnumerable<T>, Lista<T>
    {

        private T[] E;
        private int _n;
        public int Elemszam { get { return _n; } }

        public TombLista(int meret = 1)
        {
            E = new T[meret];
        }

        public T Kiolvas(int index)
        {
            if (index < 0 || index > _n) throw new HibasIndexKivetel();
            return E[index];
        }

        public void Modosit(int index, T ertek)
        {
            if (index < 0 || index > _n) throw new HibasIndexKivetel();
            E[index] = ertek;
        }

        public void Hozzafuz(T ertek)
        {
            Beszur(_n, ertek);
        }

        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > _n) throw new HibasIndexKivetel();
            if (_n == E.Length) MeretNovel();

            for (int i = _n; i > index; i--)
            {
                E[i] = E[i - 1];
            }

            E[index] = ertek;
            _n++;
        }

        public void Torol(T ertek)
        {
            int db = 0;
            for (int i = 0; i < _n; i++)
            {
                if (E[i]!.Equals(ertek))
                {
                    db++;
                }
                else
                {
                    E[i - db] = E[i];
                }
            }
            _n -= db;
        }

        public void Bejar(Action<T> muvelet)
        {
            for (int i = 0; i < _n; i++)
            {
                muvelet(E[i]);
            }
        }

        private void MeretNovel()
        {
            T[] temp = E;
            E = new T[temp.Length * 2];
            for (int i = 0; i < temp.Length; i++)
            {
                E[i] = temp[i];
            }
        }

        public virtual IEnumerator<T> GetEnumerator()
        {
            return new TombListaBejaro<T>(E, _n);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class TombListaBejaro<T> : IEnumerator<T>
    {
        private readonly T[] _tarolo;
        private readonly int _n;
        private int _aktualisIndex = 0;

        private T? _current;

        public T Current => _current!;

        object? IEnumerator.Current => Current;

        public TombListaBejaro(T[] tarolo, int n)
        {
            _tarolo = tarolo;
            this._n = n;
        }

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

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
