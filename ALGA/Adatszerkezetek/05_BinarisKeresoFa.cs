using System;
using System.Collections;

namespace OE.ALGA.Adatszerkezetek
{
    public class FaHalmaz<T> : Halmaz<T> where T : IComparable<T>
    {

        FaElem<T>? gyoker;

        public FaHalmaz()
        {
            gyoker = null;
        }

        public void Beszur(T ertek)
        {
            gyoker = ReszfabaBeszur(gyoker, ertek);
        }

        private static FaElem<T> ReszfabaBeszur(FaElem<T> p, T ertek)
        {
            if (p is null) return new(ertek);
            if (ertek.CompareTo(p.tart) < 0)
            {
                p.bal = ReszfabaBeszur(p.bal, ertek);
            }
            else if (ertek.CompareTo(p.tart) > 0)
            {
                p.jobb = ReszfabaBeszur(p.jobb, ertek);
            }

            return p;
        }

        public bool Eleme(T ertek)
        {
            return ReszfaEleme(gyoker, ertek);
        }

        private static bool ReszfaEleme(FaElem<T> p, T ertek)
        {
            if (p is null) return false;
            if (p.tart.Equals(ertek)) return true;
            if (ertek.CompareTo(p.tart) < 0) return ReszfaEleme(p.bal, ertek);
            return ReszfaEleme(p.jobb, ertek);
        }

        public void Torol(T ertek)
        {
            gyoker = ReszfabolTorol(gyoker, ertek);
        }

        private static FaElem<T> ReszfabolTorol(FaElem<T> p, T ertek)
        {
            if (p is null) throw new NincsElemKivetel();

            if (p.tart.CompareTo(ertek) < 0)
            {
                p.jobb = ReszfabolTorol(p.jobb, ertek);
            }
            else
            {
                if (p.bal is null)
                {
                    p = p.jobb;
                }
                else
                {
                    if (p.jobb is null)
                    {
                        p = p.bal;
                    }
                    else
                    {
                        p.bal = KetGyerekesTorles(p, p.bal);
                    }
                }
            }

            return p;
        }

        private static FaElem<T> KetGyerekesTorles(FaElem<T> p, FaElem<T> ertek)
        {
            if (p.jobb is null)
            {
                p.jobb = KetGyerekesTorles(ertek, p.jobb);
                return p;
            } else {
                ertek.tart = p.tart;
                p = p.bal;
                return p;
            }
        }

        public void Bejar(Action<T> muvelet)
        {
            ReszfaBejarasPreOrder(gyoker, muvelet);
        }

        protected void ReszfaBejarasPreOrder(FaElem<T> p, Action<T> muvelet)
        {
            if (p is not null)
            {
                muvelet(p.tart);
                ReszfaBejarasPreOrder(p.bal, muvelet);
                ReszfaBejarasPreOrder(p.jobb, muvelet);
            }
        }

        protected void ReszfaBejarasInOrder(FaElem<T> p, Action<T> muvelet)
        {
            if (p is not null)
            {
                ReszfaBejarasPreOrder(p.bal, muvelet);
                muvelet(p.tart);
                ReszfaBejarasPreOrder(p.jobb, muvelet);
            }
        }

        protected void ReszfaBejarasPostOrder(FaElem<T> p, Action<T> muvelet)
        {
            if (p is not null)
            {
                ReszfaBejarasPreOrder(p.bal, muvelet);
                ReszfaBejarasPreOrder(p.jobb, muvelet);
                muvelet(p.tart);
            }
        }
    }

    public class FaElem<T> where T : IComparable<T>
    {
        public T tart;
        public FaElem<T>? bal;
        public FaElem<T>? jobb;

        public FaElem(T tart, FaElem<T>? bal = null, FaElem<T>? jobb = null)
        {
            this.tart = tart;
            this.bal = bal;
            this.jobb = jobb;
        }
    }
}
