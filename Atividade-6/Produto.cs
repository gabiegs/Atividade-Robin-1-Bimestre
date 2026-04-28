using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade6
{
    internal class Produto
    {
        public string Descricao { get; set; }
        public double PrecoUnitario { get; set; }
        public int Quantidade { get; set; }

        public void ReceberDados()
        {
            Console.WriteLine("Digite a descrição do produto:");
            Descricao = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("Digite o preço unitário do produto:");
                PrecoUnitario = double.Parse(Console.ReadLine());
                if (PrecoUnitario < 0)
                {
                    Console.WriteLine("Preço unitário não pode ser negativo. Tente novamente.");
                }
                else
                {
                    break;
                }

            }
            while (true)
            {
                Console.WriteLine("Digite a quantidade do produto:");
                Quantidade = int.Parse(Console.ReadLine());
                if (Quantidade < 0)
                {
                    Console.WriteLine("Quantidade não pode ser negativa. Tente novamente.");
                }
                else
                {
                    break;
                }
            }
        }
        public void ExibirDados()
        {
            Console.WriteLine("Dados do Produto:");
            Console.WriteLine($"Descrição: {Descricao}");
            Console.WriteLine($"Preço Unitário: R$ {PrecoUnitario:F2}");
            Console.WriteLine($"Quantidade: {Quantidade}");
        }
        public double CalcularSubtotal(double subtotal)
        {
            return subtotal = PrecoUnitario * Quantidade;
        }
    }
}