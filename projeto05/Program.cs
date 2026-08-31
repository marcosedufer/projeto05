using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;


namespace projeto05
{
    class Program
    {
        static void Main(string[] args)
        {
            // Cria um objeto da classe Conversão
            Conversão conversão = new Conversão();

            // Declara a variável que receberá a quantidade de milhas
            double milhas;

            // Solicita o valor ao usuário
            Console.Write("Digite a quantidade de milhas marítimas:\n ");

            // Lê e converte o valor digitado
            milhas = double.Parse(Console.ReadLine());

            // Chama o método da classe para realizar a conversão
            double quilometros = conversão.ConverterMilhasParaKm(milhas);

            // Exibe o resultado
            Console.WriteLine("O valor em quilômetros é:\n " + quilometros + " km");
        }
    }
}