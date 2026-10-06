using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{

    public class LancoltVerem<T> : Verem<T>
    {
        LancElem<T>? fej;
        public bool Ures { get { return fej is null; } }

        public T Verembol()
        {
            if (Ures) throw new NincsElemKivetel();

            LancElem<T> temp = fej;
            fej = fej.kov;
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

        public LancElem(T tart, LancElem<T> kov)
        {
            this.tart = tart;
            this.kov = kov;
        }
    }
}
