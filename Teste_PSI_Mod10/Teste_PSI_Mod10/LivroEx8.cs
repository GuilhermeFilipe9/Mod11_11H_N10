using System;
using System.Collections.Generic;
using System.Text;

namespace Teste_PSI_Mod10
{
    internal class LivroEx8
    {
        private int paginas;
        public string Titulo { get; private set; }
        private int Paginas
        {
            get { return paginas; }
            set { if (value > 0) { paginas = value; } }
        }

        public LivroEx8(string titulo, int paginas)
        {
            Titulo = titulo;
            Paginas = paginas;
        }
    }
}
