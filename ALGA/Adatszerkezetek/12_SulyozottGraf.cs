using System;

namespace OE.ALGA.Adatszerkezetek
{
    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        public float Suly { get; }

        public SulyozottEgeszGrafEl(int honnan, int hova, float suly)
            : base(honnan, hova)
        {
            Suly = suly;
        }
    }

    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        int n;
        float[,] M;

        public int CsucsokSzama { get { return n; } }

        public CsucsmatrixSulyozottEgeszGraf(int n)
        {
            this.n = n;
            M = new float[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    M[i, j] = float.NaN;
                }
            }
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
                        if (!float.IsNaN(M[i, j])) db++;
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

        public Halmaz<SulyozottEgeszGrafEl> Elek
        {
            get
            {
                var elek = new FaHalmaz<SulyozottEgeszGrafEl>();
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        if (!float.IsNaN(M[i, j])) elek.Beszur(new SulyozottEgeszGrafEl(i, j, M[i, j]));
                    }
                }

                return elek;
            }
        }

        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return !float.IsNaN(M[honnan, hova]);
        }

        public float Suly(int honnan, int hova)
        {
            if (!VezetEl(honnan, hova)) throw new NincsElKivetel();
            return M[honnan, hova];
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            var szomszedok = new FaHalmaz<int>();
            for (int i = 0; i < n; i++)
            {
                if (VezetEl(csucs, i)) szomszedok.Beszur(i);
            }

            return szomszedok;
        }
    }

    public class Utkereses
    {
        public static Szotar<V, float> Dijkstra<V, E>(SulyozottGraf<V, E> g, V start)
        {
            var L = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            var S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => L.Kiolvas(x) < L.Kiolvas(y));

            g.Csucsok.Bejar(csucs =>
            {
                L.Beir(csucs, float.PositiveInfinity);
                S.Sorba(csucs);
            });
            L.Beir(start, 0);
            S.Frissit(start);

            while (!S.Ures)
            {
                V k = S.Sorbol();
                g.Szomszedai(k).Bejar(szomszed =>
                {
                    if (L.Kiolvas(k) + g.Suly(k, szomszed) < L.Kiolvas(szomszed))
                    {
                        L.Beir(szomszed, L.Kiolvas(k) + g.Suly(k, szomszed));
                        S.Frissit(szomszed);
                    }
                });
            }

            return L;
        }
    }

    public class FeszitofaKereses
    {
        public static Szotar<V, V> Prim<V, E>(SulyozottGraf<V, E> g, V start) where V : IComparable<V>
        {
            var K = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            var P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
            var S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => K.Kiolvas(x) < K.Kiolvas(y));
            var F = new FaHalmaz<V>();

            g.Csucsok.Bejar(csucs =>
            {
                K.Beir(csucs, float.PositiveInfinity);
                S.Sorba(csucs);
                F.Beszur(csucs);
            });
            K.Beir(start, 0);
            S.Frissit(start);

            while (!S.Ures)
            {
                V k = S.Sorbol();
                F.Torol(k);
                g.Szomszedai(k).Bejar(szomszed =>
                {
                    if (F.Eleme(szomszed) && g.Suly(k, szomszed) < K.Kiolvas(szomszed))
                    {
                        K.Beir(szomszed, g.Suly(k, szomszed));
                        P.Beir(szomszed, k);
                        S.Frissit(szomszed);
                    }
                });
            }

            return P;
        }

        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g, V start = default!) where E : SulyozottGrafEl<V>, IComparable<E>
        {
            var H = new HasitoSzotarTulcsordulasiTerulettel<V, int>(g.CsucsokSzama);
            var S = new KupacPrioritasosSor<E>(g.ElekSzama, (x, y) => x.Suly < y.Suly);
            var A = new FaHalmaz<E>();

            int id = 0;
            g.Csucsok.Bejar(csucs => H.Beir(csucs, id++));
            g.Elek.Bejar(el => S.Sorba(el));

            while (!S.Ures)
            {
                E el = S.Sorbol();
                if (H.Kiolvas(el.Honnan) != H.Kiolvas(el.Hova))
                {
                    A.Beszur(el);
                    int a = H.Kiolvas(el.Honnan);
                    int b = H.Kiolvas(el.Hova);
                    g.Csucsok.Bejar(csucs =>
                    {
                        if (H.Kiolvas(csucs) == b) H.Beir(csucs, a);
                    });
                }
            }

            return A;
        }
    }
}
