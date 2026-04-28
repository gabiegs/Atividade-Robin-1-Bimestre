using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade_4
{
    internal class CalculadoraDeSalario
    {
        public string NomeFuncionario;
        public double SalarioBase;
        public double SalarioFinal;

        public void ReceberDados()
        {
            Console.WriteLine("Digite o nome do funcionário:");
            NomeFuncionario = Console.ReadLine();
            Console.WriteLine("Digite o salário base do funcionário:");
            SalarioBase = double.Parse(Console.ReadLine());
        }

        public void CalcularAumento(double percentual)
        {
            Console.WriteLine("Digite o percentual de aumento:");
            percentual = double.Parse(Console.ReadLine());
            SalarioFinal = SalarioBase + (SalarioBase * percentual / 100);
        }

        public void CalcularDesconto(double percentual)
        {
            Console.WriteLine("Digite o percentual de desconto:");
            percentual = double.Parse(Console.ReadLine());
            SalarioFinal = SalarioFinal - (SalarioFinal * percentual / 100);
        }

        public void MostrarSalario()
        {
            Console.WriteLine($"Nome do Funcionário: {NomeFuncionario}");
            Console.WriteLine($"Salário Base: {SalarioBase}");
            Console.WriteLine($"Salário Final: {SalarioFinal}");
        }
    }
}
