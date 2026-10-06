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

        }

        private static void ReszfabaBeszur(FaElem<T> p, T ertek)
        {

        }

        public bool Eleme(T ertek)
        {

        }

        private static bool ReszfaEleme(FaElem<T> p, T ertek)
        {

        }

        public void Torol(T ertek)
        {

        }

        private static FaElem<T> ReszfabolTorol(FaElem<T> p, T ertek)
        {

        }

        private static FaElem<T> KetGyerekesTorles(FaElem<T> p, T ertek)
        {

        }

        public void Bejar(Action<T> muvelet)
        {

        }

        private static void ReszfaBejarasPreOrder(FaElem<T> p, Action<T> muvelet)
        {

        }

        private static void ReszfaBejarasInOrder(FaElem<T> p, Action<T> muvelet)
        {

        }

        private static void ReszfaBejarasPostOrder(FaElem<T> p, Action<T> muvelet){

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
