using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;

namespace Teste_PSI_Mod10
{
    internal class EmpregadoEx12
    {
        // a)
        private string nome;
        private double salario;
        // b)
        private readonly string nif;
        // c)
        private static int numEmpregados = 0;

        // a)
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        // a)
        public double Salario
        {
            get { return salario; }
            set { if (value > 0) { salario = value; } }
        }

        public string Nif
        {
            get { return nif; }
        }

        // b)
        public EmpregadoEx12(string nome, string nif, double Salario)
        {
            this.nome = nome;
            this.Salario = Salario;
            this.nif = nif;
        }

        public void Mostrar()
        {
            Console.WriteLine("{0} ({1}): {2} €", Nome, Nif, Salario);
        }

        public static int NumEmpregados()
        {
            return numEmpregados;
        }
    }
}
