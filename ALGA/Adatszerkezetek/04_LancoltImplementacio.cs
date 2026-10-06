using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{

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
            } else {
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
