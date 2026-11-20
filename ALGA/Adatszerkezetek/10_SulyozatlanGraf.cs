using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class EgeszGrafEl : GrafEl<int>, IComparable<EgeszGrafEl>
    {
        public int Honnan { get; }
        public int Hova { get; }

        public EgeszGrafEl(int honnan, int hova)
        {
            Honnan = honnan;
            Hova = hova;
        }

        public int CompareTo(EgeszGrafEl? masik)
        {
            if (masik is null) return 1;

            int eredmeny = Honnan.CompareTo(masik.Honnan);
            if (eredmeny != 0) return eredmeny;
            return Hova.CompareTo(masik.Hova);
        }

        public override bool Equals(object? obj)
        {
            return obj is EgeszGrafEl masik && CompareTo(masik) == 0;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Honnan, Hova);
        }
    }

    public class CsucsmatrixSulyozatlanEgeszGraf : SulyozatlanGraf<int, EgeszGrafEl>
    {
        int n;
        bool[,] M;

        public int CsucsokSzama { get { return n; } }

        public CsucsmatrixSulyozatlanEgeszGraf(int n)
        {
            this.n = n;
            M = new bool[n, n];
        }

        public int ElekSzama
        {
            get
            {
                int db = 0;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j]) db++;
                    }
                }

                return db;
            }
        }

        public Halmaz<int> Csucsok
        {
            get
            {
                var csucsok = new FaHalmaz<int>();
                for (int i = 0; i < n; i++)
                {
                    csucsok.Beszur(i);
                }

                return csucsok;
            }
        }

        public Halmaz<EgeszGrafEl> Elek
        {
            get
            {
                var elek = new FaHalmaz<EgeszGrafEl>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (M[i, j]) elek.Beszur(new EgeszGrafEl(i, j));
                    }
                }

                return elek;
            }
        }

        public void UjEl(int honnan, int hova)
        {
            M[honnan, hova] = true;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return M[honnan, hova];
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            var szomszedok = new FaHalmaz<int>();
            for (int i = 0; i < n; i++)
            {
                if (M[csucs, i]) szomszedok.Beszur(i);
            }

            return szomszedok;
        }
    }

    public class GrafBejarasok
    {
        public static Halmaz<V> SzelessegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet) where V : IComparable<V>
        {
            var F = new FaHalmaz<V>();
            var S = new LancoltSor<V>();
            F.Beszur(start);
            S.Sorba(start);

            while (!S.Ures)
            {
                V k = S.Sorbol();
                muvelet(k);
                g.Szomszedai(k).Bejar(szomszed =>
                {
                    if (!F.Eleme(szomszed))
                    {
                        F.Beszur(szomszed);
                        S.Sorba(szomszed);
                    }
                });
            }

            return F;
        }

        public static Halmaz<V> MelysegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet) where V : IComparable<V>
        {
            var F = new FaHalmaz<V>();
            MelysegiBejarasRekurzio(g, start, F, muvelet);
            return F;
        }

        private static void MelysegiBejarasRekurzio<V, E>(Graf<V, E> g, V k, Halmaz<V> F, Action<V> muvelet)
        {
            F.Beszur(k);
            muvelet(k);
            g.Szomszedai(k).Bejar(szomszed =>
            {
                if (!F.Eleme(szomszed))
                {
                    MelysegiBejarasRekurzio(g, szomszed, F, muvelet);
                }
            });
        }
    }
}
