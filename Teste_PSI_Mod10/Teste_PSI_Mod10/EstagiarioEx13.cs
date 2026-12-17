using System;
using System.Collections.Generic;
using System.Text;

namespace Teste_PSI_Mod10
{
    internal class EstagiarioEx13: EmpregadoEx13
    {
        public EstagiarioEx13(string nome) : base(nome)
        {

        }

        // d)
        public override void MostrarInformacao()
        {
            Console.WriteLine("Nome: {0}", Nome);
            Console.WriteLine("Estagiário");
        }
    }
}
