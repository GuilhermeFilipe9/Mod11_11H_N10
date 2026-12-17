using System;
using System.Collections.Generic;
using System.Text;

namespace Teste_PSI_Mod10
{
    internal class EmpregadoEx13
    {
        protected string Nome;

        public EmpregadoEx13(string nome)
        {
            Nome = nome;
        }

        // b)
        public virtual void MostrarInformacao()
        {
            Console.WriteLine("Nome: {0}", Nome);
        }
    }
}
