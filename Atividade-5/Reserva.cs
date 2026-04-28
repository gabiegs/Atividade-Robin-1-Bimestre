using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade5
{
    internal class Reserva
    {
        public int NumeroReserva;
        public int QuantidadeDiarias;
        public double ValorDiaria;
        public double ValorTotal;

        public void ReceberDados()
        {
            Console.WriteLine("Digite o número da reserva:");
            NumeroReserva = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite a quantidade de diárias:");
            QuantidadeDiarias = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o valor da diária:");
            ValorDiaria = double.Parse(Console.ReadLine());
        }

        public void CalcularTotal(double valortotal)
        {
            valortotal = QuantidadeDiarias * ValorDiaria;
            ValorTotal = valortotal;
        }

        public void AplicarDesconto(double percentual)
        {
            Console.WriteLine("Digite o percentual de desconto:");
            percentual = double.Parse(Console.ReadLine());
            ValorTotal = ValorTotal - (ValorTotal * percentual / 100);
        }

        public void MostrarReserva()
        {
            Console.WriteLine("Número da reserva: " + NumeroReserva);
            Console.WriteLine("Quantidade de diárias: " + QuantidadeDiarias);
            Console.WriteLine("Valor da diária: " + ValorDiaria);
            Console.WriteLine("Valor total da reserva: " + ValorTotal);
        }
    }
}
