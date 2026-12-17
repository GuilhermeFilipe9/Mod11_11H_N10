using System;
using System.Collections.Generic;
using System.Text;

namespace Teste_PSI_Mod10
{
    internal class HoraEx11
    {
        private int Horas;
        private int Minutos;

        public HoraEx11(int horas)
        {
            Horas = horas;
            Minutos = 0;
        }

        public HoraEx11(int horas, int minutos): this(horas)
        {
            Minutos = minutos;
        }
    }
}
