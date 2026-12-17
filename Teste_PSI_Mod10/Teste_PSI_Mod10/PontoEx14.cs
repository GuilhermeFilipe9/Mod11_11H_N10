using System;
using System.Collections.Generic;
using System.Text;

namespace Teste_PSI_Mod10
{
    internal class PontoEx14
    {
        private int x;
        private int y;

        // a)
        public PontoEx14(int x): this(x, 0)
        {

        }

        public PontoEx14(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public double Distancia(PontoEx14 p)
        {
            return Math.Sqrt((x - p.x) * (x - p.x) + (y - p.y) * (y - p.y));
        }

        public double Distancia(int x, int y)
        {
            return Distancia(new PontoEx14(x, y));
        }

        public static void Distancia(PontoEx14 p1, PontoEx14 p2)
        {
            Console.WriteLine(p1.Distancia(p2));
        }
    }
}
