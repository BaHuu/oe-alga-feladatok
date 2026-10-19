using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class SzotarElem<K, T>
    {
        public K kulcs;
        public T tart;

        public SzotarElem(K kulcs, T tart)
        {
            this.kulcs = kulcs;
            this.tart = tart;
        }
    }

    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        private SzotarElem<K, T>?[] E;

        private Func<K, int> h;

        private LancoltLista<SzotarElem<K, T>> U;

        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            E = new SzotarElem<K, T>[meret];
            U = new LancoltLista<SzotarElem<K, T>>();
            h = kulcs => Math.Abs(hasitoFuggveny(kulcs) % E.Length);
        }

        public HasitoSzotarTulcsordulasiTerulettel(int meret)
            : this(meret, kulcs => kulcs!.GetHashCode()) { }

        private SzotarElem<K, T>? KulcsKeres(K kulcs)
        {
            var elem = E[h(kulcs)];

            if (elem is not null && elem.kulcs!.Equals(kulcs))
            {
                return elem;
            }

            foreach (var item in U)
            {
                if (item.kulcs!.Equals(kulcs))
                    return item;
            }

            return null;
        }

        public void Beir(K kulcs, T ertek)
        {
            var possibleValue = KulcsKeres(kulcs);

            if (possibleValue is not null)
            {
                possibleValue.tart = ertek;
                return;
            }

            var elem = new SzotarElem<K, T>(kulcs, ertek);
            var index = h(kulcs);
            if (E[index] is null)
            {
                E[index] = elem;
                return;
            }

            U.Hozzafuz(elem);
        }

        public T Kiolvas(K kulcs)
        {
            var possibleValue = KulcsKeres(kulcs);
            if (possibleValue is not null)
                return possibleValue.tart;
            throw new HibasKulcsKivetel();
        }

        public void Torol(K kulcs)
        {
            var elem = E[h(kulcs)];

            if (elem is not null && elem.kulcs!.Equals(kulcs))
            {
                E[h(kulcs)] = null;
                return;
            }

            foreach (var item in U)
            {
                if (item.kulcs!.Equals(kulcs))
                {
                    U.Torol(item);
                    return;
                }

            }

            throw new HibasKulcsKivetel();
        }
    }
}
