using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade6
{
    internal class Vendedor : Cliente
    {
        public string Nome { get; set; }
        public string Matricula { get; private set; }
        public double PercentualComissao { get; set; }

        public void ReceberDados()
        {
            Console.WriteLine("Digite o nome do vendedor:");
            Nome = Console.ReadLine();

            Console.WriteLine("Digite a matrícula do vendedor:");
            Matricula = Nome + "10";

            do
            {
                Console.WriteLine("Percentual não pode ser negativo.");
                Console.WriteLine("Digite o percentual de comissão do vendedor:");
                PercentualComissao = double.Parse(Console.ReadLine());

            } while (PercentualComissao < 0);

            Console.WriteLine("Percentual de comissão registrado: " + PercentualComissao + "%");
        }
        public void ExibirDados()
        {
            Console.WriteLine("Dados do Vendedor:");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"Matrícula: {Matricula}");
            Console.WriteLine($"Percentual de Comissão: {PercentualComissao}%");
        }
        public double CalcularComissao(double valorVenda)
        {
            return valorVenda * (PercentualComissao / 100);
        }
    }
}