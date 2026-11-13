using System;

namespace OE.ALGA.Optimalizalas
{
    public class VisszalepesesOptimalizacio<T>
    {
        internal int n;
        internal int[] M;
        internal T[,] R;
        internal Func<int, T, bool> ft;
        internal Func<int, T, T[], bool> fk;
        internal Func<T[], float> josag;

        public int LepesSzam { get; internal set; }

        public VisszalepesesOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft,
            Func<int, T, T[], bool> fk, Func<T[], float> josag)
        {
            this.n = n;
            this.M = M;
            this.R = R;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
        }

        internal virtual void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            for (int i = 0; i < M[szint]; i++)
            {
                LepesSzam++;
                if (ft(szint, R[szint, i]) && fk(szint, R[szint, i], E))
                {
                    E[szint] = R[szint, i];
                    if (szint == n - 1)
                    {
                        if (!van || josag(E) > josag(O))
                        {
                            Array.Copy(E, O, n);
                            van = true;
                        }
                    }
                    else
                    {
                        Backtrack(szint + 1, E, ref van, O);
                    }
                    E[szint] = default!;
                }
            }
        }

        public T[] OptimalisMegoldas()
        {
            LepesSzam = 0;
            T[] E = new T[n];
            T[] O = new T[n];
            bool van = false;

            if (n > 0) Backtrack(0, E, ref van, O);

            return O;
        }
    }

    public class VisszalepesesHatizsakPakolas
    {
        public int LepesSzam { get; internal set; }
        internal HatizsakProblema problema;

        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        internal bool Ft(int szint, bool r)
        {
            return true;
        }

        internal bool Fk(int szint, bool r, bool[] E)
        {
            int sum = 0;
            for (int i = 0; i < szint; i++)
            {
                sum += E[i] ? problema.w[i] : 0;
            }
            if (r) sum += problema.w[szint];

            return sum <= problema.Wmax;
        }

        public virtual bool[] OptimalisMegoldas()
        {
            int[] M = new int[problema.n];
            bool[,] R = new bool[problema.n, 2];
            for (int i = 0; i < problema.n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }

            var visszalepeses = new VisszalepesesOptimalizacio<bool>(problema.n, M, R, Ft, Fk, problema.OsszErtek);
            bool[] optimalisMegoldas = visszalepeses.OptimalisMegoldas();
            LepesSzam = visszalepeses.LepesSzam;

            return optimalisMegoldas;
        }

        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }

    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        Func<int, T[], float> fb;

        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft,
            Func<int, T, T[], bool> fk, Func<T[], float> josag, Func<int, T[], float> fb)
            : base(n, M, R, ft, fk, josag)
        {
            this.fb = fb;
        }

        internal override void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            for (int i = 0; i < M[szint]; i++)
            {
                LepesSzam++;
                if (ft(szint, R[szint, i]) && fk(szint, R[szint, i], E))
                {
                    E[szint] = R[szint, i];
                    if (szint == n - 1)
                    {
                        if (!van || josag(E) > josag(O))
                        {
                            Array.Copy(E, O, n);
                            van = true;
                        }
                    }
                    else if (!van || josag(E) + fb(szint, E) > josag(O))
                    {
                        Backtrack(szint + 1, E, ref van, O);
                    }
                    E[szint] = default!;
                }
            }
        }
    }

    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema)
            : base(problema) { }

        private float Fb(int szint, bool[] E)
        {
            int maradek = problema.Wmax - problema.OsszSuly(E);
            float sum = 0;
            // A tesztek lépésszámai a jelenlegi szintet is beszámító felső becsléshez tartoznak.
            for (int i = szint; i < problema.n; i++)
            {
                if (problema.w[i] <= maradek) sum += problema.p[i];
            }

            return sum;
        }

        public override bool[] OptimalisMegoldas()
        {
            int[] M = new int[problema.n];
            bool[,] R = new bool[problema.n, 2];
            for (int i = 0; i < problema.n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }

            var korlatozas = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(problema.n, M, R, Ft, Fk, problema.OsszErtek, Fb);
            bool[] optimalisMegoldas = korlatozas.OptimalisMegoldas();
            LepesSzam = korlatozas.LepesSzam;

            return optimalisMegoldas;
        }
    }
}
