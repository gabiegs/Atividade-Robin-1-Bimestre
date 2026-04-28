using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade6
{
    internal class Pagamento
    {
        public int FormaPagamento { get; set; }
        public int Parcelas { get; set; }
        public void ExibirDados()
        {
            Console.WriteLine("Dados do Pagamento:");
            string forma = FormaPagamento switch
            {
                1 => "Dinheiro",
                2 => "Cartão de Crédito",
                3 => "Cartão de Débito",
                _ => "Forma de pagamento desconhecida"
            };
            Console.WriteLine($"Forma de Pagamento: {forma}");
            if (FormaPagamento == 2)
            {
                Console.WriteLine($"Número de Parcelas: {Parcelas}");
            }
        }
        public void ValidarDados()
        {
            if (FormaPagamento < 1 || FormaPagamento > 3)
            {
                Console.WriteLine("Forma de pagamento inválida. Deve ser 1, 2 ou 3.");
                FormaPagamento = 0;
            }
            if (FormaPagamento == 2 && (Parcelas < 1 || Parcelas > 12))
            {
                Console.WriteLine("Número de parcelas inválido para cartão de crédito. Deve ser entre 1 e 12.");
                Parcelas = 0;
            }
        }
        public double CalcularAcrescimo(double valorBase)
        {
            return FormaPagamento switch
            {
                1 => valorBase,
                2 => valorBase * (1 + 1.00 * Parcelas),
                3 => valorBase * 0.05,
                _ => valorBase
            };
        }
    }
}