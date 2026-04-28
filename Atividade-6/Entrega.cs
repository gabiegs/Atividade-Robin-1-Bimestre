using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade6
{
    internal class Entrega
    {
        public string Endereco { get; set; }
        public double DistanciaKm { get; set; }
        public int tipoEntrega { get; set; }

        public void ReceberDados()
        {
            Console.WriteLine("Digite o endereço de entrega:");
            Endereco = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("Digite a distância em km para a entrega:");
                DistanciaKm = double.Parse(Console.ReadLine());
                if (DistanciaKm < 0)
                {
                    Console.WriteLine("Distância não pode ser negativa. Tente novamente.");
                }
                else
                {
                    break;
                }
            }
            Console.WriteLine("Digite o tipo de entrega (1 - Normal, 2 - Expressa):");
            tipoEntrega = int.Parse(Console.ReadLine());
        }
        public void CalcularTaxaEntrega(double valorEntrega)
        {
            double taxaBase = 0.05;
            double taxaExpressa = 0.10;
            if (tipoEntrega == 1)
            {
                valorEntrega = DistanciaKm * taxaBase;

            }
            else if (tipoEntrega == 2)
            {
                valorEntrega = DistanciaKm * taxaExpressa;
            }
            Console.WriteLine($"Valor da entrega: R$ {valorEntrega:F2}");
        }
    }
}