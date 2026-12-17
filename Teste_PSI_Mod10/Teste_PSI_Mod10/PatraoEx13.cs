using System;
using System.Collections.Generic;
using System.Text;

namespace Teste_PSI_Mod10
{
    // c)
    internal sealed class PatraoEx13: EmpregadoEx13
    {
        private int NumeroAcoes;

        public PatraoEx13(string nome, int numeroAcoes): base(nome)
        {
            NumeroAcoes = numeroAcoes;
        }

        // a) e b)
        public override void MostrarInformacao()
        {
            // Console.WriteLine("Nome: {0}", Nome); Mostrar Apenas o numero de Ações
            Console.WriteLine("Número de Ações: {0}", NumeroAcoes);
        }
    }
}
