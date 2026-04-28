using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade8
{
    internal class Reserva
    {
        public string Nome { get; set; }
        public int NumeroQuarto { get; set; }
        public int QuantidadeDiarias { get; set; }
        public double ValorDiaria { get; set; }
        public string StatusReserva { get; set; }

        public Reserva(string nome, int numeroQuarto, int quantidadeDiarias, double valorDiaria, string statusReserva)
        {
            Console.Write("Digite o nome do hóspede: ");
            nome = Console.ReadLine();
            if (nome == null)
            {
                nome = "Hóspede não informado";
            }
            Nome = nome;

            Console.Write("Digite o número do quarto: ");
            numeroQuarto = int.Parse(Console.ReadLine());
            if (numeroQuarto <= 0)
            {
                Console.WriteLine("Número do quarto inválido. Definindo como 1.");
                numeroQuarto = 1;
            }
            NumeroQuarto = numeroQuarto;

            Console.Write("Digite a quantidade de diárias: ");
            quantidadeDiarias = int.Parse(Console.ReadLine());
            if (quantidadeDiarias <= 0)
            {
                Console.WriteLine("Quantidade de diárias inválida. Definindo como 1.");
                quantidadeDiarias = 1;
            }
            QuantidadeDiarias = quantidadeDiarias;

            Console.Write("Digite o valor da diária: ");
            valorDiaria = double.Parse(Console.ReadLine());
            if (valorDiaria <= 0)
            {
                Console.WriteLine("Valor da diária inválido. Definindo como 50,00.");
                valorDiaria = 50.0;
            }
            ValorDiaria = valorDiaria;
            statusReserva = "Ativa";
            StatusReserva = statusReserva;
        }
        public void CalcularTotal(double valorTotal)
        {
            valorTotal = QuantidadeDiarias * ValorDiaria;
            Console.WriteLine($"O valor total da reserva é: R$ {valorTotal:F2}");
        }
        public void ExibirReserva()
        {
            Console.WriteLine("Informações da Reserva:");
            Console.WriteLine($"Nome do hóspede: {Nome}");
            Console.WriteLine($"Número do quarto: {NumeroQuarto}");
            Console.WriteLine($"Quantidade de diárias: {QuantidadeDiarias}");
            Console.WriteLine($"Valor da diária: R$ {ValorDiaria:F2}");
            Console.WriteLine($"Status da reserva: {StatusReserva}");
        }
        public void AdicionarDiarias(int quantidade)
        {
            Console.WriteLine("Digite a quantidade de diárias adicionais:");
            quantidade = int.Parse(Console.ReadLine());
            if (quantidade > 0)
            {
                QuantidadeDiarias += quantidade;
                Console.WriteLine($"Foram adicionadas {quantidade} diárias à reserva.");
            }
            else
            {
                Console.WriteLine("Quantidade inválida. Não foi possível adicionar diárias.");
            }
        }
        public void CancelarReserva()
        {
            StatusReserva = "Cancelada";
            Console.WriteLine("A reserva foi cancelada.");
        }
        public void ReativarReserva()
        {
            StatusReserva = "Ativa";
            Console.WriteLine("A reserva foi reativada.");
        }
    }
}