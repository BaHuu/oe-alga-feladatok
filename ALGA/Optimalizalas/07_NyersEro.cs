using System;

namespace OE.ALGA.Optimalizalas
{

    public class NyersEroHatizsakPakolas
    {
        public int LepesSzam { get; protected set; }
        HatizsakProblema problema;

        public NyersEroHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }

        public bool[] OptimalisMegoldas()
        {
            var nyersEro = new NyersEro<bool[]>((int)Math.Pow(2, problema.n), Generator, Josag);

            bool[] optimalisMegoldas = nyersEro.OptimalisMegoldas();

            LepesSzam = nyersEro.LepesSzam;

            return optimalisMegoldas;
        }

        public float Josag(bool[] pakolas)
        {
            if (!problema.Ervenyes(pakolas))
            {
                return -1;
            }

            return problema.OsszErtek(pakolas);
        }

        public bool[] Generator(int i)
        {
            bool[] k = new bool[problema.n];
            int num = i - 1;
            for (int j = 0; j < problema.n; j++)
            {
                k[j] = num / (int)Math.Pow(2, j) % 2 == 1;
            }

            return k;
        }
    }

    public class NyersEro<T>
    {
        int m;
        Func<int, T> generator;
        Func<T, float> josag;

        public int LepesSzam { get; private set; }

        public NyersEro(int m, Func<int, T> generator, Func<T, float> josag)
        {
            this.m = m;
            this.generator = generator;
            this.josag = josag;
        }

        public T OptimalisMegoldas()
        {
            LepesSzam = 0;
            T o = generator(1);
            for (int i = 2; i <= m; i++)
            {
                T x = generator(i);
                LepesSzam++;
                if (josag(x) > josag(o)) o = x;
            }

            return o;
        }
    }

    public class HatizsakProblema
    {
        public int n { get; }
        public int Wmax { get; }
        public int[] w { get; }
        public float[] p { get; }

        public HatizsakProblema(int n, int Wmax, int[] w, float[] p)
        {
            this.n = n;
            this.Wmax = Wmax;
            this.w = w;
            this.p = p;
        }

        public int OsszSuly(bool[] pakolas)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += pakolas[i] ? w[i] : 0;
            }
            return sum;
        }

        public float OsszErtek(bool[] pakolas)
        {
            float sum = 0;
            for (int i = 0; i < n; i++)
            {
                sum += pakolas[i] ? p[i] : 0;
            }

            return sum;
        }

        public bool Ervenyes(bool[] pakolas)
        {
            return OsszSuly(pakolas) <= Wmax;
        }
    }
}
