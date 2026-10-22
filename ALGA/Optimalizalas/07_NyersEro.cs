using System;

namespace OE.ALGA.Optimalizalas
{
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
                sum += p[i];
            }

            return sum;
        }

        public bool Ervenyes(bool[] pakolas)
        {
            return OsszSuly(pakolas) <= n;
        }
    }
}
