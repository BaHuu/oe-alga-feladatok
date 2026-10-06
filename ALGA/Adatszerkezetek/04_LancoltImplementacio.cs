using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{

    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        LancElem<T>? fej;

        public int Elemszam { get; private set; }

        public LancoltLista()
        {
            fej = null;
        }

        public T Kiolvas(int index)
        {
            if (index < 0 || index >= Elemszam) throw new HibasIndexKivetel();

            var tmp = fej;
            int i = 0;
            while (tmp is not null && i < index)
            {
                tmp = tmp.kov;
                i++;
            }

            if (tmp is not null) return tmp.tart;
            throw new HibasIndexKivetel();
        }

        public void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= Elemszam) throw new HibasIndexKivetel();

            var tmp = fej;
            int i = 0;
            while (tmp is not null && i < index)
            {
                tmp = tmp.kov;
                i++;
            }

            if (tmp is not null)
            {
                tmp.tart = ertek;
            }
            else
            {
                throw new HibasIndexKivetel();
            }
        }

        public void Hozzafuz(T ertek)
        {
            LancElem<T> uj = new(ertek);
            if (fej is null)
            {
                fej = uj;
            }
            else
            {
                var tmp = fej;
                while (tmp.kov is not null)
                {
                    tmp = tmp.kov;
                }
                tmp.kov = uj;
            }
        }

        public void Beszur(int index, T ertek)
        {
            if (fej is not null || index == 0)
            {
                LancElem<T> uj = new(ertek, fej);
                fej = uj;
            }
            else
            {
                var tmp = fej;
                int i = 1;

                while (tmp.kov is not null && i < index)
                {
                    tmp = tmp.kov;
                    i++;
                }

                if (i == index)
                {
                    LancElem<T> uj = new(ertek, tmp.kov);
                    tmp.kov = uj;
                }
                else
                {
                    throw new HibasIndexKivetel();
                }
            }
        }

        public void Torol(T ertek)
        {
            LancElem<T> tmp = fej;
            LancElem<T>? e = null;
            do
            {
                while (tmp is not null && !tmp.tart!.Equals(ertek))
                {
                    e = tmp;
                    tmp = tmp.kov;
                }

                if (tmp is not null)
                {
                    LancElem<T> q = tmp.kov;
                    if (e is null)
                    {
                        fej = q;
                    }
                    else
                    {
                        e.kov = q;
                    }
                    tmp = q;
                }
            } while (tmp is not null);

        }

        public void Bejar(Action<T> muvelet)
        {
            var tmp = fej;
            while (tmp is not null)
            {
                muvelet(tmp.tart);
                tmp = tmp.kov;
            }
        }

        public virtual IEnumerator<T> GetEnumerator()
        {
            return new LancoltListaBejaro<T>(fej);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class LancoltListaBejaro<T> : IEnumerator<T>
    {
        private T? _current;

        public T Current => _current!;

        object? IEnumerator.Current => Current;

        LancElem<T> fej;

        private LancElem<T> first;

        public LancoltListaBejaro(LancElem<T> fej)
        {
            first = new LancElem<T>(fej.tart, fej);
            fej = first;
        }

        public void Reset()
        {
            fej = first;
        }

        public bool MoveNext()
        {
            if (fej.kov is not null)
            {
                fej = fej.kov;
                _current = fej.tart;
            }
            return false;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }

    public class LancoltSor<T> : Sor<T>
    {
        public LancElem<T>? fej;
        public LancElem<T>? vege;
        public bool Ures { get { return vege is null; } }

        public LancoltSor()
        {
            fej = null;
            vege = null;
        }

        public void Sorba(T ertek)
        {
            if (Ures)
            {
                fej = new(ertek);
                vege = fej;
            }
            else
            {
                //var tmp = new LancElem<T>(ertek);
                vege!.kov = new LancElem<T>(ertek);
                vege = vege.kov;
            }
        }

        public T Sorbol()
        {
            if (Ures) throw new NincsElemKivetel();
            LancElem<T> temp = fej!;
            fej = fej!.kov;
            if (fej is null) vege = null;
            return temp.tart;
        }

        public T Elso()
        {
            if (Ures) throw new NincsElemKivetel();
            return vege!.tart;
        }
    }

    public class LancoltVerem<T> : Verem<T>
    {
        LancElem<T>? fej;
        public bool Ures { get { return fej is null; } }

        public LancoltVerem()
        {
            fej = null;
        }

        public T Verembol()
        {
            if (Ures) throw new NincsElemKivetel();

            LancElem<T> temp = fej!;
            fej = temp.kov;
            return temp.tart;
        }

        public void Verembe(T ertek)
        {
            if (Ures)
            {
                fej = new LancElem<T>(ertek, null);
            }
            else
            {
                //LancElem<T> temp = fej;
                fej = new LancElem<T>(ertek, fej);
            }

        }

        public T Felso()
        {
            if(Ures)
            {
                throw new NincsElemKivetel();
            } else {
                return fej.tart;
            }
        }

    }


    public class LancElem<T>
    {
        public T tart;
        public LancElem<T>? kov;

        public LancElem(T tart, LancElem<T>? kov = null)
        {
            this.tart = tart;
            this.kov = kov;
        }
    }
}
