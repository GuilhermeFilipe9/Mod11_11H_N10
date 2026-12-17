namespace Teste_PSI_Mod10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Exercicio 9
            int[] vetor = { 10, 12, 17, 14 };
            Console.WriteLine(Estatisticas.Media(vetor));
            Console.WriteLine(Estatisticas.Media(12, 13)); 

            // Exercicio das classes Animal, Cao e Gato (Exercicio 10)
            Animal[] animais = { new Cao(), new Cao(), new Gato()};
            int total_Caes = 0;

            foreach (Animal animal in animais)
            {
                animal.Som();
                if (animal is Cao) { total_Caes++; }
            }

            Console.WriteLine($"Total de Cães: {total_Caes}");

            // Exercicio 12
            EmpregadoEx12 empregadoEx12 = new EmpregadoEx12("Rui", "123456789", -500);
            empregadoEx12.Mostrar();
            Console.WriteLine($"Número de empregados: {EmpregadoEx12.NumEmpregados()}");

            // Exercicio 13
            EmpregadoEx13[] equipa = { new EmpregadoEx13("Ana"), new PatraoEx13("Manuel", 100) };
            foreach (EmpregadoEx13 e in equipa)
            {
                e.MostrarInformacao();
            }
        }
    }
}
