using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Atividade6
{
    internal class Cliente
    {
        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Cidade { get; set; }
        public void ReceberDados()
        {
            Console.WriteLine("Digite o nome do cliente:");
            Nome = Console.ReadLine();

            // Recebe e valida o CPF: aceita com ou sem pontuação e força 11 dígitos
            while (true)
            {
                Console.WriteLine("Digite o CPF do cliente (somente números ou formato 000.000.000-00):");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("CPF INVÁLIDO, faltam informações.");
                    continue;
                }

                // Remove qualquer caractere que não seja dígito
                var digits = Regex.Replace(input, "\\D", "");
                if (digits.Length != 11)
                {
                    Console.WriteLine("CPF inválido. Deve conter 11 dígitos. Tente novamente.");
                    continue;
                }

                // Formata como 000.000.000-00
                CPF = string.Format("{0}.{1}.{2}-{3}", digits.Substring(0, 3), digits.Substring(3, 3), digits.Substring(6, 3), digits.Substring(9, 2));
                break;
            }

            Console.WriteLine("Digite a cidade do cliente:");
            Cidade = Console.ReadLine();
        }
        public void ExibirDados()
        {
            Console.WriteLine("Dados do Cliente:");
            Console.WriteLine($"Nome: {Nome}");
            Console.WriteLine($"CPF: {CPF}");
            Console.WriteLine($"Cidade: {Cidade}");
        }
        public string RetornarApresentacao()
        {
            return ($"Cliente: {Nome}, CPF: {CPF}, Cidade: {Cidade}");
        }
    }
}